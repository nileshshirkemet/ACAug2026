<jsp:useBean id="clock" class="java.util.Date" />
<html>
    <head>
        <title>DemoApp</title>
    </head>
    <body>
        <h1>Hello ${empty param.user ? "Friend" : param.user}</h1>
        <b>Current Time: </b>${clock}
    </body>
</html>