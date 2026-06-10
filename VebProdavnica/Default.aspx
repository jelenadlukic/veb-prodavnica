<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="VebProdavnica.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Веб продавница</title>
    <link href="style.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="wrapper">
            <div class="header">Веб продавница</div>

            <div class="top-nav">
                <a href="Default.aspx" class="active">Веб продавница</a>
                <a href="Uputstvo.aspx">Корисничко упутство</a>
            </div>

            <div class="content">
                <div class="section-title">Претрага артикала</div>

                <table class="search-table">
                    <tr>
                        <td>
                            <asp:Label ID="LabelProizvodjac" runat="server" Text="Произвођач:" CssClass="search-label"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownListProizvodjac" runat="server" CssClass="input-small"></asp:DropDownList>
                        </td>

                        <td>
                            <asp:Label ID="LabelRam" runat="server" Text="RAM:" CssClass="search-label"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownListRam" runat="server" CssClass="input-small"></asp:DropDownList>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="LabelProcesor" runat="server" Text="Процесор:" CssClass="search-label"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownListProcesor" runat="server" CssClass="input-small"></asp:DropDownList>
                        </td>

                        <td>
                            <asp:Label ID="LabelKamera" runat="server" Text="Камера:" CssClass="search-label"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownListKamera" runat="server" CssClass="input-small"></asp:DropDownList>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="LabelEkran" runat="server" Text="Екран:" CssClass="search-label"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownListEkran" runat="server" CssClass="input-small"></asp:DropDownList>
                        </td>

                        <td colspan="2">
                            <asp:Button ID="ButtonTrazi" runat="server" Text="Тражи" CssClass="btn-search" OnClick="ButtonTrazi_Click" />
                        </td>
                    </tr>
                </table>

                <asp:Label ID="LabelPoruka" runat="server" CssClass="message"></asp:Label>

                <div class="grid-container">
                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="gridview">
                        <Columns>
                            <asp:ImageField HeaderText="Слика" DataImageUrlField="Slika">
                                <ControlStyle Width="80px" Height="80px" />
                            </asp:ImageField>

                            <asp:BoundField DataField="SifraArtikla" HeaderText="Шифра" />
                            <asp:BoundField DataField="NazivArtikla" HeaderText="Назив артикла" />
                            <asp:BoundField DataField="Proizvodjac" HeaderText="Произвођач" />
                            <asp:BoundField DataField="RamMemorija" HeaderText="RAM" />
                            <asp:BoundField DataField="Procesor" HeaderText="Процесор" />
                            <asp:BoundField DataField="Kamera" HeaderText="Камера" />
                            <asp:BoundField DataField="Ekran" HeaderText="Екран" DataFormatString="{0:0.#}" />
                            <asp:BoundField DataField="Cena" HeaderText="Цена" DataFormatString="{0:N0} дин." />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <div class="footer">
           
              
            </div>
        </div>
    </form>
</body>
</html>