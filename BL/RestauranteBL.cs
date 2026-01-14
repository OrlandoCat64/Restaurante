using DL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class RestauranteBL
    {

        public static ML.Result GetAll()
        {
            ML.Result result = new ML.Result();
            result.Objects = new List<object>();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.connection.GetConnection()))
                {
                    SqlCommand cmd = new SqlCommand("RestauranteGetAll", context);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();

                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            ML.RestauranteML restauranteML = new ML.RestauranteML
                            {
                                IdRestaurante = Convert.ToInt32(row["IdRestaurante"]),
                                Nombre = row["Nombre"].ToString(),
                                Slogan = row["Slogan"].ToString(),
                                Capacidad = Convert.ToInt32(row["Capacidad"]),
                                FechaApertura = Convert.ToDateTime(row["FechaApertura"])
                            };

                            result.Objects.Add(restauranteML);
                        }

                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontraron restaurantes.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }





        public static ML.Result GetById(int idRestaurante)
        {
            ML.Result result = new ML.Result();
            result.Objects = new List<object>();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.connection.GetConnection()))
                {
                    SqlCommand cmd = new SqlCommand("RestauranteGetById", context);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();

                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            ML.RestauranteML restauranteML = new ML.RestauranteML
                            {
                                IdRestaurante = Convert.ToInt32(row["IdRestaurante"]),
                                Nombre = row["Nombre"].ToString(),
                                Slogan = row["Slogan"].ToString(),
                                Capacidad = Convert.ToInt32(row["Capacidad"]),
                                FechaApertura = Convert.ToDateTime(row["FechaApertura"])
                            };

                            result.Objects.Add(restauranteML);
                        }

                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontraron restaurantes.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static ML.Result Delete(int idRestaurante)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.connection.GetConnection()))
                {
                    string query = "DeleteRestaurante";

                    SqlCommand cmd = new SqlCommand(query, context);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdRestaurante", idRestaurante);

                    context.Open();
                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se puede eliminar.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }


        public static ML.Result Add(ML.RestauranteML restauranteML)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.connection.GetConnection()))
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = context;
                    cmd.CommandText = "AddRestaurante";
                    cmd.CommandType = CommandType.StoredProcedure;



                    cmd.Parameters.AddWithValue("@Nombre", restauranteML.Nombre);
                    cmd.Parameters.AddWithValue("@Slogan", restauranteML.Slogan);
                    cmd.Parameters.AddWithValue("@Capacidad", restauranteML.Capacidad);
                    cmd.Parameters.AddWithValue("@FechaApertura", restauranteML.FechaApertura);



                    context.Open();
                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se pudo agregar el usuario.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }


    }
}


