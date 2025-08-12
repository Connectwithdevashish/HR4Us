import { Component, OnInit } from '@angular/core';
import { MaterialModel } from '../../material.model';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { User } from '../../services/user';
import { usercred, userLogInModel } from '../../_model/user_model';
import { ToastrService } from 'ngx-toastr';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  imports: [MaterialModel, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login implements OnInit {
  
  loginForm! : FormGroup;
  logInresponse! : usercred;

  constructor(private userService : User,
    private fb : FormBuilder,
    private toaster: ToastrService,
    private route: Router) {}

  ngOnInit(): void {
    this.loginForm = this.fb.group({
      username: ['', Validators.compose([Validators.required, Validators.minLength(4)])],
      password: ['', Validators.compose([Validators.required, Validators.minLength(6)])]
    })
  }

  loginUser(){
    if(this.loginForm.valid){
      let data: userLogInModel = this.loginForm.value as userLogInModel;

      this.userService.logIn(data).subscribe({
        next: (value) => {
          this.logInresponse = value;
          localStorage.setItem('token', this.logInresponse.token);
          localStorage.setItem('refreshToken', this.logInresponse.refreshToken);
          localStorage.setItem('userRole', this.logInresponse.userRole);

          this.route.navigateByUrl('/');
      },
      error: (error) => {
        console.log('login failed with erorr: ', error);
        this.toaster.error('Login failed. Please check your credentials.', 'Error');
      }
    })}
  }
}
