# App_Data

Runtime-only data for the web application. Local SQL Server/LocalDB database
files and the `logs` directory are intentionally excluded from Git.

Production deployments should store databases outside the web root and point
`DefaultConnection` at that server. Application diagnostics are written to
`App_Data/logs/emobile-store.log` when file logging is available; the file is
rotated at approximately 1 MB.
