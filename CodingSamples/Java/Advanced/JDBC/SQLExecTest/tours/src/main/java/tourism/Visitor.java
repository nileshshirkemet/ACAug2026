package tourism;

import java.sql.Timestamp;

public record Visitor(String id, int visitCount, Timestamp lastVisit, int rating) {
    
    public String stars() {
        return "*".repeat(rating);
    }
}
