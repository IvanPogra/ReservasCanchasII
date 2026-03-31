<%@ Page Title="Menu principal" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Menu.aspx.vb" Inherits="ReservasCanchasII.Menu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Menú Principal</h2>

    <asp:Button ID="btnReservas" runat="server" Text="Ir a Reservas" PostBackUrl="~/Reservas.aspx" />
    <br />
    <br />
    <asp:Button ID="btnEventos" runat="server" Text="Ir a Eventos" PostBackUrl="~/Eventos.aspx" />
</asp:Content>
