using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using VideoSystemWeb.BLL;
using VideoSystemWeb.Entity;
namespace VideoSystemWeb.DAL
{
    public class Anag_Collaboratori_DAL : Base_DAL
    {
        //singleton
        private static volatile Anag_Collaboratori_DAL instance;
        private static object objForLock = new Object();

        private Anag_Collaboratori_DAL() { }

        public static Anag_Collaboratori_DAL Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (objForLock)
                    {
                        if (instance == null)
                            instance = new Anag_Collaboratori_DAL();
                    }
                }
                return instance;
            }
        }

        public Anag_Collaboratori getCollaboratoreById(int idCollaboratore, ref Esito esito)
        {
            Anag_Collaboratori collaboratore = new Anag_Collaboratori();
            try
            {
                using (SqlConnection con = new SqlConnection(sqlConstr))
                {
                    string query = "SELECT * FROM anag_collaboratori where id = " + idCollaboratore.ToString();
                    using (SqlCommand cmd = new SqlCommand(query))
                    {
                        using (SqlDataAdapter sda = new SqlDataAdapter())
                        {
                            cmd.Connection = con;
                            sda.SelectCommand = cmd;
                            using (DataTable dt = new DataTable())
                            {
                                sda.Fill(dt);
                                if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
                                {
                                    collaboratore.Id = dt.Rows[0].Field<int>("id");
                                    collaboratore.Cognome = dt.Rows[0].Field<string>("cognome");
                                    collaboratore.Nome = dt.Rows[0].Field<string>("nome");
                                    collaboratore.CodiceFiscale = dt.Rows[0].Field<string>("codiceFiscale");
                                    collaboratore.PathFoto = dt.Rows[0].Field<string>("pathFoto");
                                    collaboratore.Nazione = dt.Rows[0].Field<string>("nazione");
                                    collaboratore.ComuneNascita = dt.Rows[0].Field<string>("comuneNascita");
                                    collaboratore.ProvinciaNascita = dt.Rows[0].Field<string>("provinciaNascita");
                                    collaboratore.DataNascita = dt.Rows[0]["dataNascita"] != DBNull.Value ? dt.Rows[0].Field<DateTime>("dataNascita") : DateTime.MinValue;
                                    collaboratore.ComuneRiferimento = dt.Rows[0].Field<string>("comuneRiferimento");
                                    collaboratore.RegioneRiferimento = dt.Rows[0].Field<string>("regioneRiferimento");
                                    collaboratore.PartitaIva = dt.Rows[0].Field<string>("partitaIva");
                                    collaboratore.NomeSocieta = dt.Rows[0].Field<string>("nomeSocieta");
                                    collaboratore.Iban = dt.Rows[0].Field<string>("iban");
                                    collaboratore.Assunto = dt.Rows[0].Field<bool>("assunto");
                                    collaboratore.Note = dt.Rows[0].Field<string>("note");
                                    collaboratore.Attivo = dt.Rows[0].Field<bool>("attivo");
                                    collaboratore.Qualifiche = Anag_Qualifiche_Collaboratori_DAL.Instance.getQualificheByIdCollaboratore(ref esito, collaboratore.Id);
                                    collaboratore.Indirizzi = Anag_Indirizzi_Collaboratori_DAL.Instance.getIndirizziByIdCollaboratore(ref esito, collaboratore.Id);
                                    collaboratore.Email = Anag_Email_Collaboratori_DAL.Instance.getEmailByIdCollaboratore(ref esito, collaboratore.Id);
                                    collaboratore.Telefoni = Anag_Telefoni_Collaboratori_DAL.Instance.getTelefoniByIdCollaboratore(ref esito, collaboratore.Id);
                                    collaboratore.Documenti = Anag_Documenti_Collaboratori_DAL.Instance.getDocumentiByIdCollaboratore(ref esito, collaboratore.Id);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                esito.Codice = Esito.ESITO_KO_ERRORE_GENERICO;
                esito.Descrizione = ex.Message + Environment.NewLine + ex.StackTrace;
            }
            return collaboratore;
        }

        public Anag_Collaboratori GetCollaboratoreByCF(string cfCollaboratore, ref Esito esito)
        {
            Anag_Collaboratori collaboratore = new Anag_Collaboratori();
            try
            {
                using (SqlConnection con = new SqlConnection(sqlConstr))
                {
                    string query = "SELECT * FROM anag_collaboratori where codiceFiscale = '" + cfCollaboratore.Trim() + "'";
                    using (SqlCommand cmd = new SqlCommand(query))
                    {
                        using (SqlDataAdapter sda = new SqlDataAdapter())
                        {
                            cmd.Connection = con;
                            sda.SelectCommand = cmd;
                            using (DataTable dt = new DataTable())
                            {
                                sda.Fill(dt);
                                if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
                                {
                                    collaboratore.Id = dt.Rows[0].Field<int>("id");
                                    collaboratore.Cognome = dt.Rows[0].Field<string>("cognome");
                                    collaboratore.Nome = dt.Rows[0].Field<string>("nome");
                                    collaboratore.CodiceFiscale = dt.Rows[0].Field<string>("codiceFiscale");
                                    collaboratore.PathFoto = dt.Rows[0].Field<string>("pathFoto");
                                    collaboratore.Nazione = dt.Rows[0].Field<string>("nazione");
                                    collaboratore.ComuneNascita = dt.Rows[0].Field<string>("comuneNascita");
                                    collaboratore.ProvinciaNascita = dt.Rows[0].Field<string>("provinciaNascita");
                                    collaboratore.DataNascita = dt.Rows[0]["dataNascita"] != DBNull.Value ? dt.Rows[0].Field<DateTime>("dataNascita") : DateTime.MinValue;
                                    collaboratore.ComuneRiferimento = dt.Rows[0].Field<string>("comuneRiferimento");
                                    collaboratore.RegioneRiferimento = dt.Rows[0].Field<string>("regioneRiferimento");
                                    collaboratore.PartitaIva = dt.Rows[0].Field<string>("partitaIva");
                                    collaboratore.NomeSocieta = dt.Rows[0].Field<string>("nomeSocieta");
                                    collaboratore.Iban = dt.Rows[0].Field<string>("iban");
                                    collaboratore.Assunto = dt.Rows[0].Field<bool>("assunto");
                                    collaboratore.Note = dt.Rows[0].Field<string>("note");
                                    collaboratore.Attivo = dt.Rows[0].Field<bool>("attivo");
                                    collaboratore.Qualifiche = Anag_Qualifiche_Collaboratori_DAL.Instance.getQualificheByIdCollaboratore(ref esito, collaboratore.Id);
                                    collaboratore.Indirizzi = Anag_Indirizzi_Collaboratori_DAL.Instance.getIndirizziByIdCollaboratore(ref esito, collaboratore.Id);
                                    collaboratore.Email = Anag_Email_Collaboratori_DAL.Instance.getEmailByIdCollaboratore(ref esito, collaboratore.Id);
                                    collaboratore.Telefoni = Anag_Telefoni_Collaboratori_DAL.Instance.getTelefoniByIdCollaboratore(ref esito, collaboratore.Id);
                                    collaboratore.Documenti = Anag_Documenti_Collaboratori_DAL.Instance.getDocumentiByIdCollaboratore(ref esito, collaboratore.Id);
                                }
                                else
                                {
                                    return null;
                                }

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                esito.Codice = Esito.ESITO_KO_ERRORE_GENERICO;
                esito.Descrizione = ex.Message + Environment.NewLine + ex.StackTrace;
            }
            return collaboratore;
        }

        public List<Anag_Collaboratori> CaricaListaCollaboratori(ref Esito esito, bool soloAttivi = true)
        {
            List<Anag_Collaboratori> listaCollaboratori = new List<Anag_Collaboratori>();
            try
            {
                using (SqlConnection con = new SqlConnection(sqlConstr))
                {
                    string query = "SELECT * FROM anag_collaboratori";
                    if (soloAttivi) query += " WHERE ATTIVO = 1";
                    using (SqlCommand cmd = new SqlCommand(query))
                    {
                        using (SqlDataAdapter sda = new SqlDataAdapter())

                        {
                            cmd.Connection = con;
                            sda.SelectCommand = cmd;
                            using (DataTable dt = new DataTable())
                            {
                                sda.Fill(dt);
                                if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
                                {
                                    foreach (DataRow riga in dt.Rows)
                                    {

                                        // private int id;
                                        //private string cognome;
                                        //private string nome;
                                        //private string codiceFiscale;
                                        //private string pathFoto;
                                        //private string nazione;
                                        //private string comuneNascita;
                                        //private string provinciaNascita;
                                        //private DateTime dataNascita;
                                        //private string comuneRiferimento;
                                        //private string partitaIva;
                                        //private string nomeSocieta;
                                        //private bool assunto;
                                        //private string note;
                                        //private bool attivo;

                                        Anag_Collaboratori collaboratore = new Anag_Collaboratori();
                                        collaboratore.Id = riga.Field<int>("id");
                                        collaboratore.Cognome = riga.Field<string>("cognome");
                                        collaboratore.Nome = riga.Field<string>("nome");
                                        collaboratore.CodiceFiscale = riga.Field<string>("codiceFiscale");
                                        collaboratore.PathFoto = riga.Field<string>("pathFoto");
                                        collaboratore.Nazione = riga.Field<string>("nazione");
                                        collaboratore.ComuneNascita = riga.Field<string>("comuneNascita");
                                        collaboratore.ProvinciaNascita = riga.Field<string>("provinciaNascita");
                                        collaboratore.DataNascita = riga["dataNascita"] != DBNull.Value ? riga.Field<DateTime>("dataNascita") : DateTime.MinValue;
                                        collaboratore.ComuneRiferimento = riga.Field<string>("comuneRiferimento");
                                        collaboratore.RegioneRiferimento = riga.Field<string>("regioneRiferimento");
                                        collaboratore.PartitaIva = riga.Field<string>("partitaIva");
                                        collaboratore.NomeSocieta = riga.Field<string>("nomeSocieta");
                                        collaboratore.Iban = riga.Field<string>("iban");
                                        collaboratore.Assunto = riga.Field<bool>("assunto");
                                        collaboratore.Note = riga.Field<string>("note");
                                        collaboratore.Attivo = riga.Field<bool>("attivo");
                                        collaboratore.Qualifiche = Anag_Qualifiche_Collaboratori_DAL.Instance.getQualificheByIdCollaboratore(ref esito, collaboratore.Id);
                                        collaboratore.Indirizzi = Anag_Indirizzi_Collaboratori_DAL.Instance.getIndirizziByIdCollaboratore(ref esito, collaboratore.Id);
                                        collaboratore.Email = Anag_Email_Collaboratori_DAL.Instance.getEmailByIdCollaboratore(ref esito, collaboratore.Id);
                                        collaboratore.Telefoni = Anag_Telefoni_Collaboratori_DAL.Instance.getTelefoniByIdCollaboratore(ref esito, collaboratore.Id);

                                        listaCollaboratori.Add(collaboratore);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                esito.Codice = Esito.ESITO_KO_ERRORE_GENERICO;
                esito.Descrizione = ex.Message + Environment.NewLine + ex.StackTrace;
            }

            return listaCollaboratori;
        }

        public int CreaCollaboratore(Anag_Collaboratori collaboratore, ref Esito esito)
        {
            //@cognome varchar(50),
            //@nome varchar(50),
            //@codiceFiscale varchar(16),
            //@pathFoto varchar(100) = null,
            //@nazione varchar(50),
            //@comuneNascita varchar(50),
            //@provinciaNascita varchar(2),
            //@dataNascita datetime,
            //@comuneRiferimento varchar(50),
            //@partitaIva varchar(11) = null,
            //@nomeSocieta varchar(50) = null,
            //@assunto bit,
            //@note varchar(max) = null,
            //@attivo bit

            //Esito esito = new Esito();
            Anag_Utenti utente = ((Anag_Utenti)HttpContext.Current.Session[SessionManager.UTENTE]);

            try
            {
                using (SqlConnection con = new SqlConnection(sqlConstr))
                {
                    using (SqlCommand StoreProc = new SqlCommand("InsertCollaboratore"))
                    {
                        using (SqlDataAdapter sda = new SqlDataAdapter())
                        {
                            StoreProc.Connection = con;
                            sda.SelectCommand = StoreProc;
                            StoreProc.CommandType = CommandType.StoredProcedure;

                            StoreProc.Parameters.Add("@id", SqlDbType.Int).Direction = ParameterDirection.Output;

                            // PARAMETRI PER LOG UTENTE
                            SqlParameter idUtente = new SqlParameter("@idUtente", utente.id);
                            idUtente.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(idUtente);

                            SqlParameter nomeUtente = new SqlParameter("@nomeUtente", utente.username);
                            nomeUtente.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(nomeUtente);
                            // FINE PARAMETRI PER LOG UTENTE

                            SqlParameter cognome = new SqlParameter("@cognome", collaboratore.Cognome);
                            cognome.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(cognome);

                            SqlParameter nome = new SqlParameter("@nome", collaboratore.Nome);
                            nome.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(nome);

                            SqlParameter codiceFiscale = new SqlParameter("@codiceFiscale", collaboratore.CodiceFiscale);
                            codiceFiscale.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(codiceFiscale);

                            SqlParameter pathFoto = new SqlParameter("@pathFoto", collaboratore.PathFoto);
                            pathFoto.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(pathFoto);

                            SqlParameter nazione = new SqlParameter("@nazione", collaboratore.Nazione);
                            nazione.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(nazione);

                            SqlParameter comuneNascita = new SqlParameter("@comuneNascita", collaboratore.ComuneNascita);
                            comuneNascita.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(comuneNascita);

                            SqlParameter provinciaNascita = new SqlParameter("@provinciaNascita", collaboratore.ProvinciaNascita);
                            provinciaNascita.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(provinciaNascita);

                            SqlParameter dataNascita = new SqlParameter("@dataNascita", collaboratore.DataNascita);
                            dataNascita.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(dataNascita);

                            SqlParameter comuneRiferimento = new SqlParameter("@comuneRiferimento", collaboratore.ComuneRiferimento);
                            comuneRiferimento.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(comuneRiferimento);

                            SqlParameter regioneRiferimento = new SqlParameter("@regioneRiferimento", collaboratore.RegioneRiferimento);
                            regioneRiferimento.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(regioneRiferimento);

                            SqlParameter partitaIva = new SqlParameter("@partitaIva", collaboratore.PartitaIva);
                            partitaIva.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(partitaIva);

                            SqlParameter nomeSocieta = new SqlParameter("@nomeSocieta", collaboratore.NomeSocieta);
                            nomeSocieta.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(nomeSocieta);

                            SqlParameter iban = new SqlParameter("@iban", collaboratore.Iban);
                            iban.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(iban);

                            SqlParameter note = new SqlParameter("@note", collaboratore.Note);
                            note.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(note);

                            SqlParameter assunto = new SqlParameter("@assunto", collaboratore.Assunto);
                            assunto.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(assunto);

                            SqlParameter attivo = new SqlParameter("@attivo", collaboratore.Attivo);
                            attivo.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(attivo);

                            SqlParameter idClientiFornitori = new SqlParameter("@id_clienti_fornitori", collaboratore.IdClientiFornitori.HasValue ? (object)collaboratore.IdClientiFornitori.Value : DBNull.Value);
                            idClientiFornitori.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(idClientiFornitori);

                            StoreProc.Connection.Open();

                            StoreProc.ExecuteNonQuery();

                            // read output value from @NewId
                            int iReturn = Convert.ToInt32(StoreProc.Parameters["@id"].Value);

                            return iReturn;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                esito.Codice = Esito.ESITO_KO_ERRORE_SCRITTURA_TABELLA;
                esito.Descrizione = "Anag_Collaboratori_DAL.cs - CreaCollaboratore " + Environment.NewLine + ex.Message + Environment.NewLine + ex.StackTrace;
            }


            return 0;
        }

        public Esito AggiornaCollaboratore(Anag_Collaboratori collaboratore)
        {
            Anag_Utenti utente = ((Anag_Utenti)HttpContext.Current.Session[SessionManager.UTENTE]);
            Esito esito = new Esito();
            try
            {
                using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(sqlConstr))
                {
                    using (System.Data.SqlClient.SqlCommand StoreProc = new System.Data.SqlClient.SqlCommand("UpdateCollaboratore"))
                    {
                        using (System.Data.SqlClient.SqlDataAdapter sda = new System.Data.SqlClient.SqlDataAdapter())
                        {
                            StoreProc.Connection = con;
                            sda.SelectCommand = StoreProc;
                            StoreProc.CommandType = CommandType.StoredProcedure;

                            // PARAMETRI PER LOG UTENTE
                            System.Data.SqlClient.SqlParameter idUtente = new SqlParameter("@idUtente", utente.id);
                            idUtente.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(idUtente);

                            System.Data.SqlClient.SqlParameter nomeUtente = new SqlParameter("@nomeUtente", utente.username);
                            nomeUtente.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(nomeUtente);
                            // FINE PARAMETRI PER LOG UTENTE

                            System.Data.SqlClient.SqlParameter id = new System.Data.SqlClient.SqlParameter("@id", collaboratore.Id);
                            id.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(id);

                            System.Data.SqlClient.SqlParameter cognome = new System.Data.SqlClient.SqlParameter("@cognome", collaboratore.Cognome);
                            cognome.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(cognome);

                            System.Data.SqlClient.SqlParameter nome = new System.Data.SqlClient.SqlParameter("@nome", collaboratore.Nome);
                            nome.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(nome);

                            System.Data.SqlClient.SqlParameter codiceFiscale = new System.Data.SqlClient.SqlParameter("@codiceFiscale", collaboratore.CodiceFiscale);
                            codiceFiscale.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(codiceFiscale);

                            System.Data.SqlClient.SqlParameter pathFoto = new System.Data.SqlClient.SqlParameter("@pathFoto", collaboratore.PathFoto);
                            pathFoto.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(pathFoto);

                            System.Data.SqlClient.SqlParameter nazione = new System.Data.SqlClient.SqlParameter("@nazione", collaboratore.Nazione);
                            nazione.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(nazione);

                            System.Data.SqlClient.SqlParameter comuneNascita = new System.Data.SqlClient.SqlParameter("@comuneNascita", collaboratore.ComuneNascita);
                            comuneNascita.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(comuneNascita);

                            System.Data.SqlClient.SqlParameter provinciaNascita = new System.Data.SqlClient.SqlParameter("@provinciaNascita", collaboratore.ProvinciaNascita);
                            provinciaNascita.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(provinciaNascita);

                            System.Data.SqlClient.SqlParameter dataNascita = new System.Data.SqlClient.SqlParameter("@dataNascita", collaboratore.DataNascita);
                            dataNascita.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(dataNascita);

                            System.Data.SqlClient.SqlParameter comuneRiferimento = new System.Data.SqlClient.SqlParameter("@comuneRiferimento", collaboratore.ComuneRiferimento);
                            comuneRiferimento.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(comuneRiferimento);

                            SqlParameter regioneRiferimento = new SqlParameter("@regioneRiferimento", collaboratore.RegioneRiferimento);
                            regioneRiferimento.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(regioneRiferimento);

                            System.Data.SqlClient.SqlParameter partitaIva = new System.Data.SqlClient.SqlParameter("@partitaIva", collaboratore.PartitaIva);
                            partitaIva.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(partitaIva);

                            System.Data.SqlClient.SqlParameter nomeSocieta = new System.Data.SqlClient.SqlParameter("@nomeSocieta", collaboratore.NomeSocieta);
                            nomeSocieta.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(nomeSocieta);

                            System.Data.SqlClient.SqlParameter iban = new System.Data.SqlClient.SqlParameter("@iban", collaboratore.Iban);
                            iban.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(iban);

                            System.Data.SqlClient.SqlParameter note = new System.Data.SqlClient.SqlParameter("@note", collaboratore.Note);
                            note.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(note);

                            System.Data.SqlClient.SqlParameter assunto = new System.Data.SqlClient.SqlParameter("@assunto", collaboratore.Assunto);
                            assunto.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(assunto);

                            System.Data.SqlClient.SqlParameter attivo = new System.Data.SqlClient.SqlParameter("@attivo", collaboratore.Attivo);
                            attivo.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(attivo);

                            SqlParameter idClientiFornitori = new SqlParameter("@id_clienti_fornitori", collaboratore.IdClientiFornitori.HasValue ? (object)collaboratore.IdClientiFornitori.Value : DBNull.Value);
                            idClientiFornitori.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(idClientiFornitori);

                            StoreProc.Connection.Open();

                            int iReturn = StoreProc.ExecuteNonQuery();

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                esito.Codice = Esito.ESITO_KO_ERRORE_SCRITTURA_TABELLA;
                esito.Descrizione = "Anag_Collaboratori_DAL.cs - aggiornaCollaboratore " + Environment.NewLine + ex.Message + Environment.NewLine + ex.StackTrace;
            }

            return esito;
        }

        public Esito EliminaCollaboratore(int idCollaboratore)
        {
            Anag_Utenti utente = ((Anag_Utenti)HttpContext.Current.Session[SessionManager.UTENTE]);
            Esito esito = new Esito();
            try
            {
                using (SqlConnection con = new SqlConnection(sqlConstr))
                {
                    using (SqlCommand StoreProc = new SqlCommand("DeleteCollaboratore"))
                    {
                        using (SqlDataAdapter sda = new SqlDataAdapter())
                        {
                            StoreProc.Connection = con;
                            sda.SelectCommand = StoreProc;
                            StoreProc.CommandType = CommandType.StoredProcedure;

                            SqlParameter id = new SqlParameter("@id", SqlDbType.Int);
                            id.Direction = ParameterDirection.Input;
                            id.Value = idCollaboratore;

                            // PARAMETRI PER LOG UTENTE
                            SqlParameter idUtente = new SqlParameter("@idUtente", utente.id);
                            idUtente.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(idUtente);

                            SqlParameter nomeUtente = new SqlParameter("@nomeUtente", utente.username);
                            nomeUtente.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(nomeUtente);
                            // FINE PARAMETRI PER LOG UTENTE


                            StoreProc.Parameters.Add(id);

                            StoreProc.Connection.Open();

                            int iReturn = StoreProc.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                esito.Codice = Esito.ESITO_KO_ERRORE_SCRITTURA_TABELLA;
                esito.Descrizione = "Anag_Collaboratori_DAL.cs - EliminaCollaboratore " + Environment.NewLine + ex.Message + Environment.NewLine + ex.StackTrace;
            }

            return esito;
        }

        public Esito RemoveCollaboratore(int idCollaboratore)
        {
            Anag_Utenti utente = ((Anag_Utenti)HttpContext.Current.Session[SessionManager.UTENTE]);
            Esito esito = new Esito();
            try
            {
                using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(sqlConstr))
                {
                    using (System.Data.SqlClient.SqlCommand StoreProc = new System.Data.SqlClient.SqlCommand("RemoveCollaboratore"))
                    {
                        using (System.Data.SqlClient.SqlDataAdapter sda = new System.Data.SqlClient.SqlDataAdapter())
                        {
                            StoreProc.Connection = con;
                            sda.SelectCommand = StoreProc;
                            StoreProc.CommandType = CommandType.StoredProcedure;

                            System.Data.SqlClient.SqlParameter id = new System.Data.SqlClient.SqlParameter("@id", idCollaboratore);
                            id.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(id);

                            // PARAMETRI PER LOG UTENTE
                            SqlParameter idUtente = new SqlParameter("@idUtente", utente.id);
                            idUtente.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(idUtente);

                            SqlParameter nomeUtente = new SqlParameter("@nomeUtente", utente.username);
                            nomeUtente.Direction = ParameterDirection.Input;
                            StoreProc.Parameters.Add(nomeUtente);
                            // FINE PARAMETRI PER LOG UTENTE


                            StoreProc.Connection.Open();

                            int iReturn = StoreProc.ExecuteNonQuery();

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                esito.Codice = Esito.ESITO_KO_ERRORE_SCRITTURA_TABELLA;
                esito.Descrizione = "Anag_Collaboratori_DAL.cs - RemoveCollaboratore " + Environment.NewLine + ex.Message + Environment.NewLine + ex.StackTrace;
            }

            return esito;
        }

        public int SalvaListaComunicazioni(string nomeLista, DataTable dt_collaboratori, ref Esito esito)
        {
            Anag_Utenti utente = ((Anag_Utenti)HttpContext.Current.Session[SessionManager.UTENTE]);

            using (SqlConnection conn = new SqlConnection(sqlConstr))
            using (SqlCommand cmd = new SqlCommand("dbo.InsertListaComunicazioni", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // PARAMETRI PER LOG UTENTE
                SqlParameter idUtente = new SqlParameter("@idUtente", utente.id);
                idUtente.Direction = ParameterDirection.Input;
                cmd.Parameters.Add(idUtente);

                SqlParameter nomeUtente = new SqlParameter("@nomeUtente", utente.username);
                nomeUtente.Direction = ParameterDirection.Input;
                cmd.Parameters.Add(nomeUtente);
                // FINE PARAMETRI PER LOG UTENTE

                cmd.Parameters.Add("@nomeLista", SqlDbType.VarChar, 50).Value = nomeLista;

                SqlParameter parametro = cmd.Parameters.Add("@idCollaboratori", SqlDbType.Structured);
                parametro.TypeName = "dbo.ListaIdCollaboratori";
                parametro.Value = dt_collaboratori;

                conn.Open();
                object risultato = cmd.ExecuteScalar();

                return Convert.ToInt32(risultato);
            }
        }

        public int DeleteListaComunicazioni(string nomeLista, ref Esito esito)
        {
            Anag_Utenti utente = ((Anag_Utenti)HttpContext.Current.Session[SessionManager.UTENTE]);

            using (SqlConnection conn = new SqlConnection(sqlConstr))
            using (SqlCommand cmd = new SqlCommand("dbo.DeleteListaComunicazioni", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // PARAMETRI PER LOG UTENTE
                SqlParameter idUtente = new SqlParameter("@idUtente", utente.id);
                idUtente.Direction = ParameterDirection.Input;
                cmd.Parameters.Add(idUtente);

                SqlParameter nomeUtente = new SqlParameter("@nomeUtente", utente.username);
                nomeUtente.Direction = ParameterDirection.Input;
                cmd.Parameters.Add(nomeUtente);
                // FINE PARAMETRI PER LOG UTENTE

                cmd.Parameters.Add("@nomeLista", SqlDbType.VarChar, 50).Value = nomeLista;

                conn.Open();
                object risultato = cmd.ExecuteScalar();

                return Convert.ToInt32(risultato);
            }
        }

        public List<ListaComunicazioni> GetListeComunicazioni()
        {
            List<ListaComunicazioni> lista = new List<ListaComunicazioni>();
            try
            {
                using (SqlConnection con = new SqlConnection(sqlConstr))
                {
                    string query = "SELECT * FROM tab_listeComunicazioni";
                    using (SqlCommand cmd = new SqlCommand(query))
                    {
                        using (SqlDataAdapter sda = new SqlDataAdapter())
                        {
                            cmd.Connection = con;
                            sda.SelectCommand = cmd;
                            using (DataTable dt = new DataTable())
                            {
                                sda.Fill(dt);
                                if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
                                {
                                    foreach (DataRow riga in dt.Rows)
                                    {
                                        ListaComunicazioni listaComunicazioni = new ListaComunicazioni();
                                        listaComunicazioni.Id = riga.Field<int>("id");
                                        listaComunicazioni.NomeLista = riga.Field<string>("nomeLista");
                                        lista.Add(listaComunicazioni);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exception or log error
            }
            return lista;
        }
    }
}