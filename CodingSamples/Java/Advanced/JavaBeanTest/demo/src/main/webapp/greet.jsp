<jsp:useBean id="greeter" class="app.components.GreetingBean" scope="application" />
<jsp:setProperty name="greeter" property="person" param="guest" />
<jsp:setProperty name="greeter" property="period" />
<html>
    <head>
        <title>DemoApp</title>
    </head>
    <body>
        <h1>
            <font color="${greeter.nextChoice}">${greeter.greetMessage}</font>
        </h1>
        <form method="post">
            <p>
                <b>Person: </b>
                <input required name="guest" /> 
            </p>
            <p>
                <b>Period:</b>
                <select name="period">
                    <option>Night</option>
                    <option>Morning</option>
                    <option>Afternoon</option>
                    <option>Evening</option>
                </select>
            </p>
            <input type="submit" value="Update" />
        </form>
    </body>
</html>