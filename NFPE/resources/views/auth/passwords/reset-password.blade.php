@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')
        <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
        <div class="col-md-6 ps-3 pt-4 ">
            <h4>Reset Password</h4>

            @if(session('status'))
                <div class="alert alert-success">{{ session('status') }}</div>
            @elseif(session('error'))
                <div class="alert alert-danger">{{ session('error') }}</div>
            @endif
            @if ($errors->any())
                <div class="alert alert-danger">
                    <ul class="mb-0">
                        @foreach ($errors->all() as $error)
                            <li>{{ $error }}</li> 
                        @endforeach
                    </ul>
                </div>
            @endif

            <form method="POST" class="border p-3 shadow-sm bg-white-10 mt-3" action="{{ route('student.password.update', $student->id) }}">
                @csrf
                <div class="mb-3">
                    <label class="form-label">User Name</label>
                    <input type="text" class="form-control" value="{{ $student->username }}" readonly>
                </div>
                <div class="mb-3">
                    <label class="form-label">New Password</label>
                    <input type="password" class="form-control" name="new_password" required>
                </div>
                <div class="mb-3">
                    <label class="form-label">Confirm New Password</label>
                    <input type="password" class="form-control" name="new_password_confirmation" required>
                </div>
                <button type="submit" class="btn btn-primary" onclick="return confirm('Are you sure to reset password?')">Reset Password</button>
            </form>
        </div>
        </div>
    </div>
</div>
@endsection
