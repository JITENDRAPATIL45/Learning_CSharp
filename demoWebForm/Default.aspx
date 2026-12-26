
<!DOCTYPE html>
<html>
<head runat="server">
    <title>My First Web Form</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="font-family: Arial; margin: 40px;">
            <h2>Greeting App</h2>
            
            <asp:Label ID="lblPrompt" runat="server" Text="Enter your name: "></asp:Label>
            <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
            <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
            
            <br /><br />
            <asp:Label ID="lblResult" runat="server" ForeColor="Green" Font-Bold="true"></asp:Label>
        </div>
    </form>
</body>
</html>
