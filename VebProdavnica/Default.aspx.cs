using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace VebProdavnica
{
    public partial class Default : System.Web.UI.Page
    {
        DataProvider dp;

        protected void Page_Load(object sender, EventArgs e)
        {
            string putanja = Server.MapPath("~/prodavnica.txt");
            dp = new DataProvider(putanja);

            if (!IsPostBack)
            {
                PopuniPadajucuListu(DropDownListProizvodjac, dp.UcitajProizvodjace());
                PopuniPadajucuListu(DropDownListRam, dp.UcitajRamMemorije());
                PopuniPadajucuListu(DropDownListProcesor, dp.UcitajProcesore());
                PopuniPadajucuListu(DropDownListKamera, dp.UcitajKamere());
                PopuniPadajucuListu(DropDownListEkran, dp.UcitajEkrane());

                PrikaziArtikle(dp.UcitajPodatkeIzFajla());
            }
        }

        private void PopuniPadajucuListu(DropDownList ddl, List<string> vrednosti)
        {
            ddl.Items.Clear();

            ddl.Items.Add(new ListItem(""));

            foreach (string vrednost in vrednosti)
            {
                ddl.Items.Add(new ListItem(vrednost, vrednost));
            }
        }

        private void PrikaziArtikle(List<Artikal> artikli)
        {
            GridView1.DataSource = artikli;
            GridView1.DataBind();

            if (artikli == null || artikli.Count == 0)
            {
                LabelPoruka.Text = "Нема артикала који одговарају изабраним параметрима.";
            }
            else
            {
                LabelPoruka.Text = string.Empty;
            }
        }

        protected void ButtonTrazi_Click(object sender, EventArgs e)
        {
            string proizvodjac = DropDownListProizvodjac.SelectedValue;
            string ramMemorija = DropDownListRam.SelectedValue;
            string procesor = DropDownListProcesor.SelectedValue;
            string kamera = DropDownListKamera.SelectedValue;
            string ekran = DropDownListEkran.SelectedValue;

            List<Artikal> rezultat = dp.FiltrirajPodatke(
                proizvodjac,
                ramMemorija,
                procesor,
                kamera,
                ekran
            );

            PrikaziArtikle(rezultat);
        }
    }
}