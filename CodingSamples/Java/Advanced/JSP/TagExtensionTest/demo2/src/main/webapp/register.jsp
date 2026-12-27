<%@ taglib prefix="c" uri="jakarta.tags.core" %>
<jsp:useBean id="model" class="tourism.SiteManager" />
<html>
    <head>
        <title>DemoApp</title>
    </head>
    <body>
        <h1>Welcome Visitor</h1>
        <h2>Register Visit</h2>
        <form method="post">
            <p>
                <b>Your Name: </b>
                <input required type="text" name="person" />
            </p>
            <p>
                <b>Experience: </b>
                <select name="feedback">
                    <option value="5">Fantastic</option>
                    <option value="4">Fine</option>
                    <option value="3">Average</option>
                    <option value="2">Poor</option>
                    <option value="1">Pathetic</option>
                </select>
            </p>
            <input type="submit" name="accept" value="Confirm" />
        </form>
        <c:if test="${param.accept == 'Confirm'}">
            <c:if test="${model.registerVisit(param.person, param.feedback)}">
                <c:redirect url="index.jsp" />
            </c:if>
        </c:if>
        <p>
            <a href="index.jsp">Our Visitors</a>
        </p>
    </body>
</html>