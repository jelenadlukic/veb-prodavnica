using System;
using System.Collections.Generic;
using System.IO;

namespace VebProdavnica
{
    public class DataProvider
    {
        private string _putanjaDoFajla;

        public string Poruka { get; set; }

        public DataProvider(string putanja)
        {
            _putanjaDoFajla = putanja;
        }

        public List<Artikal> UcitajPodatkeIzFajla()
        {
            try
            {
                List<Artikal> listaArtikala = new List<Artikal>();

                using (StreamReader sr = new StreamReader(_putanjaDoFajla))
                {
                    string red;

                    while ((red = sr.ReadLine()) != null)
                    {
                        if (!string.IsNullOrWhiteSpace(red))
                        {
                            Artikal artikal = new Artikal
                            {
                                SifraArtikla = red.Substring(0, 6).Trim(),
                                NazivArtikla = red.Substring(6, 25).Trim(),
                                Proizvodjac = red.Substring(31, 20).Trim(),
                                RamMemorija = red.Substring(51, 5).Trim(),
                                Procesor = red.Substring(56, 15).Trim(),
                                Kamera = red.Substring(71, 10).Trim(),
                                Ekran = red.Substring(81, 5).Trim(),
                                Slika = "~" + red.Substring(91, 30).Trim(),
                                Cena = red.Substring(121, 10).Trim()
                            };

                            listaArtikala.Add(artikal);
                        }
                    }
                }

                return listaArtikala;
            }
            catch (Exception ex)
            {
                Poruka = ex.Message;
                return null;
            }
        }

        public List<string> UcitajProizvodjace()
        {
            List<Artikal> listaArtikala = UcitajPodatkeIzFajla();
            List<string> proizvodjaci = new List<string>();

            if (listaArtikala != null)
            {
                foreach (Artikal artikal in listaArtikala)
                {
                    if (!proizvodjaci.Contains(artikal.Proizvodjac))
                    {
                        proizvodjaci.Add(artikal.Proizvodjac);
                    }
                }
            }

            return proizvodjaci;
        }

        public List<string> UcitajRamMemorije()
        {
            List<Artikal> listaArtikala = UcitajPodatkeIzFajla();
            List<string> ramMemorije = new List<string>();

            if (listaArtikala != null)
            {
                foreach (Artikal artikal in listaArtikala)
                {
                    if (!ramMemorije.Contains(artikal.RamMemorija))
                    {
                        ramMemorije.Add(artikal.RamMemorija);
                    }
                }
            }

            return ramMemorije;
        }

        public List<string> UcitajProcesore()
        {
            List<Artikal> listaArtikala = UcitajPodatkeIzFajla();
            List<string> procesori = new List<string>();

            if (listaArtikala != null)
            {
                foreach (Artikal artikal in listaArtikala)
                {
                    if (!procesori.Contains(artikal.Procesor))
                    {
                        procesori.Add(artikal.Procesor);
                    }
                }
            }

            return procesori;
        }

        public List<string> UcitajKamere()
        {
            List<Artikal> listaArtikala = UcitajPodatkeIzFajla();
            List<string> kamere = new List<string>();

            if (listaArtikala != null)
            {
                foreach (Artikal artikal in listaArtikala)
                {
                    if (!kamere.Contains(artikal.Kamera))
                    {
                        kamere.Add(artikal.Kamera);
                    }
                }
            }

            return kamere;
        }

        public List<string> UcitajEkrane()
        {
            List<Artikal> listaArtikala = UcitajPodatkeIzFajla();
            List<string> ekrani = new List<string>();

            if (listaArtikala != null)
            {
                foreach (Artikal artikal in listaArtikala)
                {
                    if (!ekrani.Contains(artikal.Ekran))
                    {
                        ekrani.Add(artikal.Ekran);
                    }
                }
            }

            return ekrani;
        }

        public List<Artikal> FiltrirajPodatke(
            string proizvodjac = "",
            string ramMemorija = "",
            string procesor = "",
            string kamera = "",
            string ekran = "")
        {
            List<Artikal> sviArtikli = UcitajPodatkeIzFajla();
            List<Artikal> rezultat = new List<Artikal>();

            foreach (Artikal artikal in sviArtikli)
            {
                if (
                    (string.IsNullOrWhiteSpace(proizvodjac) || artikal.Proizvodjac == proizvodjac) &&
                    (string.IsNullOrWhiteSpace(ramMemorija) || artikal.RamMemorija == ramMemorija) &&
                    (string.IsNullOrWhiteSpace(procesor) || artikal.Procesor == procesor) &&
                    (string.IsNullOrWhiteSpace(kamera) || artikal.Kamera == kamera) &&
                    (string.IsNullOrWhiteSpace(ekran) || artikal.Ekran == ekran)
                   )
                {
                    rezultat.Add(artikal);
                }
            }

            return rezultat;
        }
    }
}