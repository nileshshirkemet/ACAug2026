package app.components;

public class GreetingBean {
    
    private String person;

    private String period;

    private int next;

    public String getPerson() {
        return person;
    }

    public void setPerson(String person) {
        this.person = person;
    }

    public String getPeriod() {
        return period;
    }

    public void setPeriod(String period) {
        this.period = period;
    }
    
    public String getGreetMessage() {
        if(person == null)
            return "Welcome Visitor";
        return "Good %s %s".formatted(period, person);
    }

    public synchronized String getNextChoice() {
        String[] colors = {"violet", "indigo", "blue", "green", "yellow", "orange", "red"};
        return colors[next++ % colors.length];
    }
}
