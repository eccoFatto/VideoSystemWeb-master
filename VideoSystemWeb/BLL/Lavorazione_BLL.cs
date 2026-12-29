using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using VideoSystemWeb.DAL;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace VideoSystemWeb.BLL
{
    public class Lavorazione_BLL
    {
        //singleton
        private static volatile Lavorazione_BLL instance;
        private static object objForLock = new Object();
        private Lavorazione_BLL() { }
        public static Lavorazione_BLL Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (objForLock)
                    {
                        if (instance == null)
                            instance = new Lavorazione_BLL();
                    }
                }
                return instance;
            }
        }

        public DataTable GetAllLavorazioniDisponibili(ref Esito esito)
        {
            string ricercaLavorazioni = "select * from tab_dati_agenda  " +
                                        "where codice_lavoro <> '' AND codice_lavoro IS NOT NULL "+
                                        // "and data_inizio_impegno >= GETDATE() " +
                                        "order by codice_lavoro desc";

            esito = new Esito();
            return Base_DAL.GetDatiBySql(ricercaLavorazioni, ref esito);
        }
    }
}