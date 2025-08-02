using Microsoft.Data.SqlClient;
using MiProyecto_04.Models;
using System.Data;

namespace MiProyecto_04.Data;

public class LibrosContext
{
    private readonly string _connectionString;

    public LibrosContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<Im253e04libro> List()
    {
        var lista = new List<Im253e04libro>();
        using var con = new SqlConnection(_connectionString);
        var cmd = new SqlCommand("SELECT * FROM Im253e04libro", con);
        con.Open();
        var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            lista.Add(new Im253e04libro
            {
                Id = (Guid)dr["Id"],
                Autor = dr["Autor"]?.ToString(),
                Editorial = dr["Editorial"]?.ToString(),
                Isbn = dr["Isbn"]?.ToString(),
                Foto = dr["Foto"]?.ToString()
            });
        }
        return lista;
    }

    public Im253e04libro? Details(Guid id)
    {
        using var con = new SqlConnection(_connectionString);
        var cmd = new SqlCommand("SELECT * FROM Im253e04libro WHERE Id = @id", con);
        cmd.Parameters.Add("id", SqlDbType.UniqueIdentifier).Value = id;

        con.Open();
        var dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            return new Im253e04libro
            {
                Id = (Guid)dr["Id"],
                Autor = dr["Autor"]?.ToString(),
                Editorial = dr["Editorial"]?.ToString(),
                Isbn = dr["Isbn"]?.ToString(),
                Foto = dr["Foto"]?.ToString()
            };
        }
        return null;
    }

    public void Create(Im253e04libro libro)
    {
        using var con = new SqlConnection(_connectionString);
        var cmd = new SqlCommand("INSERT INTO Im253e04libro (Id, Autor, Editorial, Isbn, Foto) VALUES (@id, @aut, @edi, @isbn, @foto)", con);
        cmd.Parameters.AddWithValue("id", libro.Id);
        cmd.Parameters.AddWithValue("aut", libro.Autor ?? "");
        cmd.Parameters.AddWithValue("edi", libro.Editorial ?? "");
        cmd.Parameters.AddWithValue("isbn", libro.Isbn ?? "");
        cmd.Parameters.AddWithValue("foto", libro.Foto ?? "");
        con.Open();
        cmd.ExecuteNonQuery();
    }

    public void Edit(Im253e04libro libro)
    {
        using var con = new SqlConnection(_connectionString);
        var cmd = new SqlCommand("UPDATE Im253e04libro SET Autor = @aut, Editorial = @edi, Isbn = @isbn, Foto = @foto WHERE Id = @id", con);
        cmd.Parameters.AddWithValue("id", libro.Id);
        cmd.Parameters.AddWithValue("aut", libro.Autor ?? "");
        cmd.Parameters.AddWithValue("edi", libro.Editorial ?? "");
        cmd.Parameters.AddWithValue("isbn", libro.Isbn ?? "");
        cmd.Parameters.AddWithValue("foto", libro.Foto ?? "");
        con.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(Guid id)
    {
        using var con = new SqlConnection(_connectionString);
        var cmd = new SqlCommand("DELETE FROM Im253e04libro WHERE Id = @id", con);
        cmd.Parameters.AddWithValue("id", id);
        con.Open();
        cmd.ExecuteNonQuery();
    }
}
