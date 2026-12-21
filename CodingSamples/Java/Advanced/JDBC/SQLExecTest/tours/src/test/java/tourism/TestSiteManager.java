package tourism;

import org.junit.jupiter.api.Assertions;
import org.junit.jupiter.api.Test;

public class TestSiteManager {
    
    @Test
    public void getVisitorsTest() {
        var manager = new SiteManager();
        var result = manager.getVisitors();
        Assertions.assertNotEquals(0, result.size());
    }

    @Test
    public void registerVisitTest() {
        var manager = new SiteManager();
        var result = manager.registerVisit("Akash", 5);
        Assertions.assertTrue(result);
    }
}
