export interface UsuarioActual {
  id: number;
  nombreUsuario: string;
  nombreCompleto: string;
  rol: string;
  debeCambiarPassword?: boolean;
}

export interface LoginRequest {
  nombreUsuario: string;
  password: string;
}

export interface LoginSocioRequest {
  documento: string;
  password: string;
}

export interface CambiarPasswordRequest {
  passwordActual: string;
  passwordNueva: string;
}

export interface LoginResponse {
  token: string;
  expiraUtc: string;
  usuario: UsuarioActual;
}
