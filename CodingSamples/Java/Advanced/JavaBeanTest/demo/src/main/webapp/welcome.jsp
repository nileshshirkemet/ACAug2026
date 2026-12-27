<%
    String person = request.getParameter("user");
    if(person == null)
        person = "Friend";
%>
<html>
	<head>
		<title>DemoApp</title>
	</head>
	<body>
		<h1>Welcome <%=person%></h1>
        <b>Current Time: </b><%=new java.util.Date()%>
	</body>
</html>

