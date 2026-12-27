package app.components;

import java.sql.Connection;
import java.sql.SQLException;

import com.zaxxer.hikari.HikariConfig;
import com.zaxxer.hikari.HikariDataSource;

public class SalesDB {
    
    private static final HikariDataSource pool = new HikariDataSource(
        new HikariConfig("db.properties")
    );

    public static Connection connect() throws SQLException {
        return pool.getConnection();
    }

}
