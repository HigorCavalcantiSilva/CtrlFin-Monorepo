export interface AuthUser {
  id: number;
  email: string;
}

export interface LoginRequest {
  email: string;
  senha: string;
  permanecerConectado: boolean;
}

export interface RegisterRequest extends LoginRequest {
  confirmacaoSenha: string;
}
