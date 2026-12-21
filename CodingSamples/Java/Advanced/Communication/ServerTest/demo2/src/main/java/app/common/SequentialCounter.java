package app.common;

import java.util.concurrent.atomic.AtomicLong;

public class SequentialCounter implements SimpleCounter {
    
    private final AtomicLong current;

    private final int step;

    public SequentialCounter(long start, int step) {
        this.current = new AtomicLong(start);
        this.step = step;
    }

    public long nextCount() {
        return current.addAndGet(step);
    }
}
