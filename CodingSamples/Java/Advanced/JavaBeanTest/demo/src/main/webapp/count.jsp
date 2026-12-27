<jsp:useBean id="counter" class="app.components.CountingBean" scope="session" />
<jsp:setProperty name="counter" property="step" value="1" />
<html>
    <head>
        <title>DemoApp</title>
    </head>
    <body>
        <h1>Welcome Visitor</h1>
        <b>Number of Greetings: </b>${counter.nextCount}
    </body>
</html>