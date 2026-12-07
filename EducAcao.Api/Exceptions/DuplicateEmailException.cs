namespace EducAcao.Api.Exceptions;

public class DuplicateEmailException(string email) : 
    Exception($"O e-mail '{email}' já consta cadastrado no sistema.");