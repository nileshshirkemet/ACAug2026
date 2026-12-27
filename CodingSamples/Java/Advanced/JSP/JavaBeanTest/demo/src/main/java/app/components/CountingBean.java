package app.components;

public class CountingBean {
    
    private int step;

    private long current;

    public int getStep() {
        return step;
    }

    public void setStep(int value) {
        step = value;
    }

    public synchronized long getNextCount() {
        return current += step;
    }
}
