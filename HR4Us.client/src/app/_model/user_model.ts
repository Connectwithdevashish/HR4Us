export interface UserRegisterModel{
    username: string,
    email:string,
    name:string,
    password:string,
    phone:string
}

export interface usercred {
    token: string;
    refreshToken: string;
    userRole: string;
}

export interface userLogInModel{
    username: string;
    password: string;
}