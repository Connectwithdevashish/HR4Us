import { Routes } from '@angular/router';
import { Home } from './component/home/home';
import { Register } from './component/register/register';
import { Login } from './component/login/login';
import { ConfirmOtp } from './component/confirm-otp/confirm-otp';

export const routes: Routes = [
    {path:'', component: Home},
    {path:'register', component: Register},
    {path:'login', component: Login},
    {path:'confirmOtp', component: ConfirmOtp}
];
