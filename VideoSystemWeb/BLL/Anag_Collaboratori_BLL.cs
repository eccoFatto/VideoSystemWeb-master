using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using VideoSystemWeb.DAL;
using VideoSystemWeb.Entity;
namespace VideoSystemWeb.BLL
{
    public class Anag_Collaboratori_BLL
    {
        //singleton
        private static volatile Anag_Collaboratori_BLL instance;
        private static object objForLock = new Object();
        private Anag_Collaboratori_BLL() { }
        public static Anag_Collaboratori_BLL Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (objForLock)
                    {
                        if (instance == null)
                            instance = new Anag_Collaboratori_BLL();
                    }
                }
                return instance;
            }
        }
        
        public int CreaCollaboratore(Anag_Collaboratori collaboratore, ref Esito esito)
        {
            int iREt = Anag_Collaboratori_DAL.Instance.CreaCollaboratore(collaboratore, ref esito);

            return iREt;
        }

        public bool IsCFCollaboratoreEsistente(Anag_Collaboratori collaboratore, ref Esito esito)
        {
            Anag_Collaboratori collaboratoreEsistente = Anag_Collaboratori_DAL.Instance.GetCollaboratoreByCF(collaboratore.CodiceFiscale, ref esito);
            return (esito.Codice == Esito.ESITO_OK && collaboratoreEsistente != null);
        }

        public Esito AggiornaCollaboratore(Anag_Collaboratori collaboratore)
        {
            Esito esito = Anag_Collaboratori_DAL.Instance.AggiornaCollaboratore(collaboratore);

            return esito;
        }

        public Esito EliminaCollaboratore(int idCollaboratore)
        {
            Esito esito = Anag_Collaboratori_DAL.Instance.EliminaCollaboratore(idCollaboratore);

            return esito;
        }

        public Anag_Collaboratori getCollaboratoreById(int idCollaboratore,ref Esito esito)
        {
            Anag_Collaboratori collaboratore = Anag_Collaboratori_DAL.Instance.getCollaboratoreById(idCollaboratore, ref esito);
            return collaboratore;
        }

        public List<Anag_Collaboratori> getAllCollaboratori(ref Esito esito)
        {
            return Anag_Collaboratori_DAL.Instance.CaricaListaCollaboratori(ref esito,false);
        }
        public Esito RemoveCollaboratore(int idCollaboratore)
        {
            return Anag_Collaboratori_DAL.Instance.RemoveCollaboratore(idCollaboratore);
        }

        public DataTable RicercaSocieta(string ragioneSociale, ref Esito esito)
        {
            string queryRicerca = "";
            ragioneSociale = ragioneSociale.Trim().Replace("'", "''");

            queryRicerca = "SELECT ID, RAGIONESOCIALE as [Ragione Sociale] FROM anag_clienti_fornitori WHERE attivo = 1 AND ragioneSociale LIKE '%" + ragioneSociale +"%'";

            DataTable dtSocieta = Base_DAL.GetDatiBySql(queryRicerca, ref esito);

            return dtSocieta;
        }

        public Esito SalvaListaComunicazioni(string nomeLista, Hashtable elencoCollaboratori)
        {
            Esito esito = new Esito();
            try
            {

                DataTable dt_collaboratori = new DataTable();

                dt_collaboratori.Columns.Add("id_collaboratore", typeof(int));

                foreach (DictionaryEntry item in elencoCollaboratori)
                {
                    int idCollaboratore = Convert.ToInt32(item.Key);
                    dt_collaboratori.Rows.Add(idCollaboratore);
                }

                int iRet = Anag_Collaboratori_DAL.Instance.SalvaListaComunicazioni(nomeLista, dt_collaboratori, ref esito);
            }
            catch (Exception ex)
            {
                esito.Codice = Esito.ESITO_KO_ERRORE_GENERICO;
                esito.Descrizione = "Errore durante il salvataggio della lista di comunicazioni: " + ex.Message;
            }


            return esito;
        }

        public Esito DeleteListaComunicazioni(string nomeLista)
        {
            Esito esito = new Esito();
            try
            {
                int iRet = Anag_Collaboratori_DAL.Instance.DeleteListaComunicazioni(nomeLista, ref esito);
            }
            catch (Exception ex)
            {
                esito.Codice = Esito.ESITO_KO_ERRORE_GENERICO;
                esito.Descrizione = "Errore durante la cancellazione della lista di comunicazioni: " + ex.Message;
            }


            return esito;
        }

        public List<ListaComunicazioni> GetListeComunicazioni()
        {
            return Anag_Collaboratori_DAL.Instance.GetListeComunicazioni();
        }

        public DataTable GetCollaboratoriInListaCollaboratori(string idLista, ref Esito esito)
        {
            string queryRicerca = "SELECT coll.id, coll.Cognome, coll.Nome, coll.codicefiscale AS CF, ISNULL(tel.naz_pref + tel.numero, '') AS[Numero tel.], coll.comunenascita AS[Comune Nascita], CONVERT(VARCHAR(10), coll.datanascita, 103) AS[Data Nascita], coll.comuneriferimento AS[Comune Rif], coll.regioneRiferimento AS[Regione Rif], coll.nomeSocieta AS Societa, coll.partitaiva AS[P.Iva], CONVERT(BIT, coll.assunto) AS Assunto, elemListe.id_collaboratore " +
                                    "FROM anag_collaboratori AS coll " +
                                    "OUTER APPLY( " +
                                    "    SELECT TOP(1) " +
                                    "        t.naz_pref, " +
                                    "        t.numero " +
                                    "    FROM anag_telefoni_collaboratori AS t " +
                                    "    WHERE t.id_collaboratore = coll.id " +
                                    "      AND t.attivo = 1 " +
                                    "    ORDER BY t.priorita ASC " +
                                    ") AS tel " +
                                    "INNER JOIN dati_elementiListeComunicazioni AS elemListe " +
                                    "    ON elemListe.id_collaboratore = coll.id " +
                                    "   AND elemListe.id_listaComunicazioni = " + idLista + " " +
                                    "WHERE coll.attivo = 1 " +
                                    "ORDER BY coll.Cognome, coll.Nome;";

            return Base_DAL.GetDatiBySql(queryRicerca, ref esito);
        }
    }
}