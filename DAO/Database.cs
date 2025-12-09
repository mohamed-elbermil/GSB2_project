using MySql.Data.MySqlClient;
using System.IO;

namespace gsbMonolith.DAO
{
    /// <summary>
    /// Provides MySQL database connection management for the gsbMonolith application.
    /// <para>
    /// In <c>DEBUG</c> mode, the class uses local development credentials.
    /// In <c>RELEASE</c> mode, credentials are provided via MSBuild-injected constants.
    /// </para>
    /// </summary>
    public class Database
    {
        /// <summary>
        /// The generated connection string used to create <see cref="MySqlConnection"/> instances.
        /// </summary>
        private readonly string connectionString;

        /// <summary>
        /// Connection string without database name, used for initial connection and database creation.
        /// </summary>
        private readonly string connectionStringWithoutDatabase;

        /// <summary>
        /// Initializes a new instance of the <see cref="Database"/> class and builds
        /// the appropriate MySQL connection string depending on the compilation mode.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        ///   <item>
        ///     <term>DEBUG</term>
        ///     <description>
        ///     Uses local MySQL credentials:
        ///     <c>localhost</c> / <c>root</c> / no password.
        ///     </description>
        ///   </item>
        ///   <item>
        ///     <term>RELEASE</term>
        ///     <description>
        ///     Uses constants (<c>AWS_HOST</c>, <c>AWS_USER</c>, <c>AWS_PASSWORD</c>)
        ///     which are replaced during the CI/MSBuild process.
        ///     </description>
        ///   </item>
        /// </list>
        /// </remarks>
        public Database()
        {
#if DEBUG
            const string host = "localhost";
            const string user = "root";
            const string password = "";
#else
            // In Release mode, read values from MSBuild-injected constants
            string host = AWS_HOST;
            string user = AWS_USER;
            string password = AWS_PASSWORD;
#endif
            connectionStringWithoutDatabase = $"server={host};user={user};password={password};";
            connectionString = $"server={host};database=gsbMonolith;user={user};password={password};";
            
            // Ensure database exists (only in DEBUG mode for safety)
#if DEBUG
            EnsureDatabaseExists();
#endif
        }

#if !DEBUG
        /// <summary>
        /// Placeholder value for the AWS host, replaced at build time by MSBuild.
        /// </summary>
        public const string AWS_HOST = "DEFAULT_HOST";

        /// <summary>
        /// Placeholder value for the AWS database user, replaced at build time by MSBuild.
        /// </summary>
        public const string AWS_USER = "DEFAULT_USER";

        /// <summary>
        /// Placeholder value for the AWS database password, replaced at build time by MSBuild.
        /// </summary>
        public const string AWS_PASSWORD = "DEFAULT_PASSWORD";
#endif

        /// <summary>
        /// Creates a new <see cref="MySqlConnection"/> using the generated connection string.
        /// </summary>
        /// <returns>
        /// A new instance of <see cref="MySqlConnection"/> configured with the internal connection string.
        /// </returns>
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        /// <summary>
        /// Ensures that the 'gsbMonolith' database exists. If it doesn't exist, creates it.
        /// Also checks if tables exist and initializes them from init.sql if needed.
        /// This method is only called in DEBUG mode for development safety.
        /// </summary>
        private void EnsureDatabaseExists()
        {
            try
            {
                using (var connection = new MySqlConnection(connectionStringWithoutDatabase))
                {
                    connection.Open();
                    
                    // Check if database exists
                    bool databaseExists = false;
                    using (var command = new MySqlCommand("SELECT SCHEMA_NAME FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = 'gsbMonolith'", connection))
                    {
                        var result = command.ExecuteScalar();
                        databaseExists = (result != null);
                    }
                    
                    if (!databaseExists)
                    {
                        // Database doesn't exist, create it
                            using (var createDbCommand = new MySqlCommand("CREATE DATABASE IF NOT EXISTS `gsbMonolith` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci", connection))
                        {
                            createDbCommand.ExecuteNonQuery();
                            System.Diagnostics.Debug.WriteLine("Base de données 'gsbMonolith' créée avec succès.");
                        }
                        
                        // After creating database, try to initialize tables from init.sql
                        InitializeDatabaseFromScript(connection);
                    }
                    else
                    {
                        // Database exists, check if tables are initialized
                        using (var checkTablesCommand = new MySqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'gsbMonolith'", connection))
                        {
                            var tableCount = Convert.ToInt32(checkTablesCommand.ExecuteScalar());
                            if (tableCount == 0)
                            {
                                System.Diagnostics.Debug.WriteLine("Base de données 'gsbMonolith' existe mais aucune table trouvée. Initialisation nécessaire.");
                                InitializeDatabaseFromScript(connection);
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                // Log error but don't throw - the application might handle the error later
                System.Diagnostics.Debug.WriteLine($"Erreur lors de la vérification/création de la base de données: {ex.Message}");
                System.Diagnostics.Debug.WriteLine("Veuillez exécuter manuellement le script init.sql pour initialiser la base de données.");
            }
        }

        /// <summary>
        /// Attempts to initialize the database by reading and executing the init.sql file.
        /// </summary>
        private void InitializeDatabaseFromScript(MySqlConnection connection)
        {
            try
            {
                string scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "init.sql");
                if (!File.Exists(scriptPath))
                {
                    // Try alternative paths
                    scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "init.sql");
                    if (!File.Exists(scriptPath))
                    {
                        scriptPath = Path.Combine(Directory.GetCurrentDirectory(), "init.sql");
                    }
                }

                if (File.Exists(scriptPath))
                {
                    System.Diagnostics.Debug.WriteLine($"Exécution du script d'initialisation: {scriptPath}");
                    string scriptContent = File.ReadAllText(scriptPath);
                    
                    // Split script into individual statements (semicolon separated)
                    string[] statements = scriptContent.Split(new[] { ";\r\n", ";\n" }, StringSplitOptions.RemoveEmptyEntries);
                    
                    foreach (string statement in statements)
                    {
                        string trimmedStatement = statement.Trim();
                        if (string.IsNullOrWhiteSpace(trimmedStatement) || 
                            trimmedStatement.StartsWith("--") || 
                            trimmedStatement.StartsWith("/*") ||
                            trimmedStatement.StartsWith("SET") ||
                            trimmedStatement.StartsWith("START") ||
                            trimmedStatement.StartsWith("COMMIT"))
                        {
                            continue; // Skip comments and transaction statements
                        }

                        // Replace USE statement to ensure we're using the correct database
                        if (trimmedStatement.StartsWith("USE", StringComparison.OrdinalIgnoreCase))
                        {
                            trimmedStatement = "USE `gsbMonolith`";
                        }

                        if (!string.IsNullOrWhiteSpace(trimmedStatement))
                        {
                            try
                            {
                                using (var command = new MySqlCommand(trimmedStatement, connection))
                                {
                                    command.CommandTimeout = 60;
                                    command.ExecuteNonQuery();
                                }
                            }
                            catch (MySqlException ex)
                            {
                                // Log but continue with other statements
                                System.Diagnostics.Debug.WriteLine($"Erreur lors de l'exécution d'une commande SQL: {ex.Message}");
                            }
                        }
                    }
                    
                    System.Diagnostics.Debug.WriteLine("Script d'initialisation exécuté avec succès.");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Fichier init.sql non trouvé à: {scriptPath}");
                    System.Diagnostics.Debug.WriteLine("Veuillez exécuter manuellement le script init.sql pour initialiser les tables.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors de l'initialisation depuis le script: {ex.Message}");
                System.Diagnostics.Debug.WriteLine("Veuillez exécuter manuellement le script init.sql pour initialiser la base de données.");
            }
        }
    }
}