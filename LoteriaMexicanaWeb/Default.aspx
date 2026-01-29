<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LoteriaMexicanaWeb._Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="LoteriaMexicana.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="hidden-print">
            <table>
                <tr>
                    <td>Correo electronico
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtCorreo" Text="jesus.fariass@gmail.com" Enabled="true" />
                    </td>
                    <td>
                        <asp:CheckBox runat="server" ID="chkDisenio" Text="Imagen completa" />
                    </td>
                </tr>
                <tr>
                    <td>Juegos a generar
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtNumeroCartas" Text="1" Enabled="true" />
                    </td>
                    <td>
                        <asp:Button runat="server" ID="btnGenerar" Text="Generar" OnClick="btnGenerar_Click" />
                    </td>
                </tr>
            </table>
        </div>
        <div>
            <asp:Label runat="server" ID="lblCartas"></asp:Label>
        </div>
    </form>
</body>
</html>
