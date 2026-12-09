using Npgsql;
using JobsApi.Data;
using JobsApi.Models;

namespace JobsApi.Repositories;

public class JobRepository
{
    private readonly Database _database;

    public JobRepository(Database database) => _database = database;

    private const string BaseQuery = @"
        SELECT j.id, j.title, j.type, j.description, j.location, j.salary,
               c.id, c.name, c.description, c.contact_email, c.contact_phone
        FROM jobs j
        INNER JOIN companies c ON c.id = j.company_id";

    public async Task<List<Job>> GetAllAsync(int page = 1, int perPage = 10)
    {
        var jobs = new List<Job>();

        using var connection = _database.CreateConnection();
        await connection.OpenAsync();

        using var command = new NpgsqlCommand(
            BaseQuery + " ORDER BY j.id LIMIT @limit OFFSET @offset", connection);
        command.Parameters.AddWithValue("limit", perPage);
        command.Parameters.AddWithValue("offset", (page - 1) * perPage);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            jobs.Add(Map(reader));

        return jobs;
    }

    public async Task<Job?> GetByIdAsync(int id)
    {
        using var connection = _database.CreateConnection();
        await connection.OpenAsync();

        using var command = new NpgsqlCommand(BaseQuery + " WHERE j.id = @id", connection);
        command.Parameters.AddWithValue("id", id);

        using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    public async Task<Job> CreateAsync(Job job)
    {
        using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var tx = await connection.BeginTransactionAsync();

        using var companyCmd = new NpgsqlCommand(@"
            INSERT INTO companies (name, description, contact_email, contact_phone)
            VALUES (@name, @description, @email, @phone)
            RETURNING id", connection, tx);
        AddCompanyParameters(companyCmd, job.Company);
        var companyId = Convert.ToInt32(await companyCmd.ExecuteScalarAsync());

        using var jobCmd = new NpgsqlCommand(@"
            INSERT INTO jobs (title, type, description, location, salary, company_id)
            VALUES (@title, @type, @description, @location, @salary, @companyId)
            RETURNING id", connection, tx);
        AddJobParameters(jobCmd, job);
        jobCmd.Parameters.AddWithValue("companyId", companyId);
        job.Id = Convert.ToInt32(await jobCmd.ExecuteScalarAsync());

        await tx.CommitAsync();
        return job;
    }

    public async Task<bool> UpdateAsync(int id, Job job)
    {
        using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var tx = await connection.BeginTransactionAsync();

        using var jobCmd = new NpgsqlCommand(@"
            UPDATE jobs
            SET title = @title, type = @type, description = @description,
                location = @location, salary = @salary
            WHERE id = @id
            RETURNING company_id", connection, tx);
        AddJobParameters(jobCmd, job);
        jobCmd.Parameters.AddWithValue("id", id);
        var result = await jobCmd.ExecuteScalarAsync();

        if (result is null)
            return false;

        var companyId = Convert.ToInt32(result);

        using var companyCmd = new NpgsqlCommand(@"
            UPDATE companies
            SET name = @name, description = @description,
                contact_email = @email, contact_phone = @phone
            WHERE id = @companyId", connection, tx);
        AddCompanyParameters(companyCmd, job.Company);
        companyCmd.Parameters.AddWithValue("companyId", companyId);
        await companyCmd.ExecuteNonQueryAsync();

        await tx.CommitAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var tx = await connection.BeginTransactionAsync();

        using var jobCmd = new NpgsqlCommand(
            "DELETE FROM jobs WHERE id = @id RETURNING company_id", connection, tx);
        jobCmd.Parameters.AddWithValue("id", id);
        var result = await jobCmd.ExecuteScalarAsync();

        if (result is null)
            return false;

        using var companyCmd = new NpgsqlCommand(
            "DELETE FROM companies WHERE id = @companyId", connection, tx);
        companyCmd.Parameters.AddWithValue("companyId", Convert.ToInt32(result));
        await companyCmd.ExecuteNonQueryAsync();

        await tx.CommitAsync();
        return true;
    }

    private static void AddJobParameters(NpgsqlCommand command, Job job)
    {
        command.Parameters.AddWithValue("title", job.Title);
        command.Parameters.AddWithValue("type", job.Type);
        command.Parameters.AddWithValue("description", (object?)job.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("location", job.Location);
        command.Parameters.AddWithValue("salary", job.Salary);
    }

    private static void AddCompanyParameters(NpgsqlCommand command, Company company)
    {
        command.Parameters.AddWithValue("name", company.Name);
        command.Parameters.AddWithValue("description", (object?)company.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("email", company.ContactEmail);
        command.Parameters.AddWithValue("phone", (object?)company.ContactPhone ?? DBNull.Value);
    }

    private static Job Map(NpgsqlDataReader r) => new Job
    {
        Id = Convert.ToInt32(r.GetValue(0)),
        Title = r.GetString(1),
        Type = r.GetString(2),
        Description = r.IsDBNull(3) ? null : r.GetString(3),
        Location = r.GetString(4),
        Salary = r.GetValue(5).ToString() ?? string.Empty,
        Company = new Company
        {
            Name = r.GetString(7),
            Description = r.IsDBNull(8) ? null : r.GetString(8),
            ContactEmail = r.GetString(9),
            ContactPhone = r.IsDBNull(10) ? null : r.GetString(10)
        }
    };
}