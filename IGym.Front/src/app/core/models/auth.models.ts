export interface UsuarioActual {
  id: number;
  nombreUsuario: string;
  nombreCompleto: string;
  rol: string;
}

export interface LoginRequest {
  nombreUsuario: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  expiraUtc: string;
  usuario: UsuarioActual;
}
