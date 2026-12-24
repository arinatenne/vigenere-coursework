namespace VigenereServer.Models;

public record RegisterDto(string Username, string Password);
public record LoginDto(string Username, string Password);
public record AuthResponse(string Token);
public record CipherRequest(string Text, string Key);
public record CipherResponse(string Result);