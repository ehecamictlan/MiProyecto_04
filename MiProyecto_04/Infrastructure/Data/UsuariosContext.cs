using Microsoft.Data.SqlClient;
using MiProyecto_04.Models;
using System.Data;

namespace MiProyecto_04.Data;

public class UsuariosContext
{
    private readonly string _connectionString;

    public UsuariosContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<Im253e04usuario> List()
    {
        var lista = new List<Im253e04usuario>();
        using var con = new SqlConnection(_connectionString);
        var cmd = new SqlCommand("SELECT * FROM Im253e04usuario", con);
        con.Open();
        var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            lista.Add(new Im253e04usuario
            {
                Id = (Guid)dr["Id"],
                Nombre = dr["Nombre"].ToString()!,
                Direccion = dr["Direccion"]?.ToString(),
                Telefono = dr["Telefono"]?.ToString(),
                Correo = dr["Correo"]?.ToString()
            });
        }
        return lista;
    }

    public Im253e04usuario? Details(Guid id)
    {
        using var con = new SqlConnection(_connectionString);
        var cmd = new SqlCommand("SELECT * FROM Im253e04usuario WHERE Id = @id", con);
        cmd.Parameters.Add("id", SqlDbType.UniqueIdentifier).Value = id;

        con.Open();
        var dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            return new Im253e04usuario
            {
                Id = (Guid)dr["Id"],
                Nombre = dr["Nombre"].ToString()!,
                Direccion = dr["Direccion"]?.ToString(),
                Telefono = dr["Telefono"]?.ToString(),
                Correo = dr["Correo"]?.ToString()
            };
        }
        return null;
    }

    public void Create(Im253e04usuario u)
    {
        using var con = new SqlConnection(_connectionString);
        var cmd = new SqlCommand("INSERT INTO Im253e04usuario (Id, Nombre, Direccion, Telefono, Correo) VALUES (@id, @no, @dir, @tel, @cor)", con);
        cmd.Parameters.AddWithValue("id", u.Id);
        cmd.Parameters.AddWithValue("no", u.Nombre);
        cmd.Parameters.AddWithValue("dir", u.Direccion ?? "");
        cmd.Parameters.AddWithValue("tel", u.Telefono ?? "");
        cmd.Parameters.AddWithValue("cor", u.Correo ?? "");
        con.Open();
        cmd.ExecuteNonQuery();
    }

    public void Edit(Im253e04usuario u)
    {
        using var con = new SqlConnection(_connectionString);
        var cmd = new SqlCommand("UPDATE Im253e04usuario SET Nombre = @no, Direccion = @dir, Telefono = @tel, Correo = @cor WHERE Id = @id", con);
        cmd.Parameters.AddWithValue("id", u.Id);
        cmd.Parameters.AddWithValue("no", u.Nombre);
        cmd.Parameters.AddWithValue("dir", u.Direccion ?? "");
        cmd.Parameters.AddWithValue("tel", u.Telefono ?? "");
        cmd.Parameters.AddWithValue("cor", u.Correo ?? "");
        con.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(Guid id)
    {
        using var con = new SqlConnection(_connectionString);
        var cmd = new SqlCommand("DELETE FROM Im253e04usuario WHERE Id = @id", con);
        cmd.Parameters.AddWithValue("id", id);
        con.Open();
        cmd.ExecuteNonQuery();
    }
}
