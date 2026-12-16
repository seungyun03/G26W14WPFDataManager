using System.IO;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
namespace G26W14WPFDataManager;
public sealed record Gundam(int Id,string Name,string Model,string Faction,string? ImageUrl);
public interface IGundamRepository {List<Gundam> GetAll();void Add(Gundam item);void Remove(int id);}
public static class DbLocation {
    public static string Default {
        get{string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"G26GuiWeeklyLabs","Week14");Directory.CreateDirectory(dir);return Path.Combine(dir,"gundams.db");}
    }
}
public class GundamDb(string path):DbContext {
    public DbSet<Gundam> Gundams=>Set<Gundam>();
    protected override void OnConfiguring(DbContextOptionsBuilder b)=>b.UseSqlite($"Data Source={path}");
}
public class EfGundamRepository:IGundamRepository {
    readonly string path;
    public EfGundamRepository(string path){this.path=path;using var db=new GundamDb(path);db.Database.EnsureCreated();}
    public List<Gundam> GetAll(){using var db=new GundamDb(path);return db.Gundams.OrderBy(x=>x.Id).ToList();}
    public void Add(Gundam item){using var db=new GundamDb(path);db.Gundams.Add(item);db.SaveChanges();}
    public void Remove(int id){using var db=new GundamDb(path);var item=db.Gundams.Find(id);if(item is null)return;db.Gundams.Remove(item);db.SaveChanges();}
}
public class SqlGundamRepository:IGundamRepository {
    readonly string path;
    public SqlGundamRepository(string path){this.path=path;using var conn=Open();using var cmd=conn.CreateCommand();cmd.CommandText="CREATE TABLE IF NOT EXISTS Gundams (Id INTEGER PRIMARY KEY AUTOINCREMENT,Name TEXT NOT NULL,Model TEXT NOT NULL,Faction TEXT NOT NULL,ImageUrl TEXT);";cmd.ExecuteNonQuery();}
    SqliteConnection Open(){var c=new SqliteConnection($"Data Source={path}");c.Open();return c;}
    public List<Gundam> GetAll(){using var c=Open();using var cmd=c.CreateCommand();cmd.CommandText="SELECT Id,Name,Model,Faction,ImageUrl FROM Gundams ORDER BY Id";using var r=cmd.ExecuteReader();List<Gundam> result=[];while(r.Read())result.Add(new(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetString(3),r.IsDBNull(4)?null:r.GetString(4)));return result;}
    public void Add(Gundam g){using var c=Open();using var cmd=c.CreateCommand();cmd.CommandText="INSERT INTO Gundams(Name,Model,Faction,ImageUrl) VALUES(@name,@model,@faction,@image)";cmd.Parameters.AddWithValue("@name",g.Name);cmd.Parameters.AddWithValue("@model",g.Model);cmd.Parameters.AddWithValue("@faction",g.Faction);cmd.Parameters.AddWithValue("@image",(object?)g.ImageUrl??DBNull.Value);cmd.ExecuteNonQuery();}
    public void Remove(int id){using var c=Open();using var cmd=c.CreateCommand();cmd.CommandText="DELETE FROM Gundams WHERE Id=@id";cmd.Parameters.AddWithValue("@id",id);cmd.ExecuteNonQuery();}
}
