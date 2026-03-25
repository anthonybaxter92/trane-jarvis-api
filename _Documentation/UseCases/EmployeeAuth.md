Feature: EmployeeAuth
    Inicio de sesión del empleado

  Scenario Outline: Inicio de sesión con credenciales validas
    Given El sistema tiene configurado Active Directory para autenticación
    When El empleado ingresa al sistema su email <usuario@example.com> y su contraseña <123456>
    And hace clic en el botón "Acceder"
    Then El sistema valida las credenciales a través de Active Directory
    And debería ser redirigido al dashboard

    Examples:
      | email   				| password |
      | usuario@example.com   	| 123456   |