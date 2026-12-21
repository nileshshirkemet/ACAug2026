package app.components;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;

public interface VisitorMixin {
    
    @JsonIgnore
    int rating();

    @JsonProperty("stars")
    String stars();
}
