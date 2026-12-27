package app.data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "counters")
public class CounterEntity {
    
    @Id
    @Column(name = "ctr_name")
    private String counterName;

    @Column(name = "cur_val")
    private int currentValue;

    public String getCounterName() {
        return counterName;
    }

    public void setCounterName(String counterName) {
        this.counterName = counterName;
    }

    public int getCurrentValue() {
        return currentValue;
    }

    public void setCurrentValue(int currentValue) {
        this.currentValue = currentValue;
    }

    public final int nextValue(int seed) {
        return ++currentValue + seed;
    }
}
