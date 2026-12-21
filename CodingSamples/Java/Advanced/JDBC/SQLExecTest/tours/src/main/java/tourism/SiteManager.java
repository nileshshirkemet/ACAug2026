package tourism;

import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.SQLException;
import java.sql.Timestamp;
import java.time.Instant;
import java.util.ArrayList;
import java.util.List;

public class SiteManager {
    
    private static Connection connectDB() throws SQLException {
        return DriverManager.getConnection("jdbc:mysql://127.0.0.1/site", "root", "root");
    }

    public List<Visitor> getVisitors() {
        try(var con = connectDB()){
            var visitors = new ArrayList<Visitor>();
            var stmt = con.createStatement();
            var rs = stmt.executeQuery("select name, visits, recent, rating from visitors");
            while(rs.next()){
                var visitor = new Visitor(
                    rs.getString("name"), 
                    rs.getInt("visits"), 
                    rs.getTimestamp("recent"), 
                    rs.getInt("rating")
                );
                visitors.add(visitor);
            }
            rs.close();
            stmt.close();
            return visitors;
        }catch(SQLException e){
            throw new RuntimeException(e);
        }
    }

    public boolean registerVisit(String visitorId, int visitorRating) {
        if(visitorId == null | visitorRating < 1 || visitorRating > 5)
            return false;
        try(var con = connectDB()){
            var visitTime = Timestamp.from(Instant.now());
            var stmt = con.prepareStatement("update visitors set visits=visits+1, recent=?, rating=? where name=?");
            stmt.setTimestamp(1, visitTime);
            stmt.setInt(2, visitorRating);
            stmt.setString(3, visitorId);
            if(stmt.executeUpdate() == 0){
                stmt.close();
                stmt = con.prepareStatement("insert into visitors values(?, 1, ?, ?)");
                stmt.setString(1, visitorId);
                stmt.setTimestamp(2, visitTime);
                stmt.setInt(3, visitorRating);
                stmt.executeUpdate();
                stmt.close();
            }
            return true;
        }catch(SQLException e){
            throw new RuntimeException(e);
        }
    }
}
