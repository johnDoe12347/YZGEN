@extends('layouts.app')
@section('content')
<div class="container">
    <h1>Add Attendance</h1>
    <form action="{{ route('attendance.store') }}" method="POST">
        @csrf
        <div class="form-group">
            <label>Student ID</label>
            <input type="number" name="student_id" class="form-control" required>
        </div>
        <div class="form-group">
            <label>Class ID</label>
            <input type="number" name="class_id" class="form-control" required>
        </div>
        <div class="form-group">
            <label>Session ID</label>
            <input type="number" name="session_id" class="form-control" required>
        </div>
        <div class="form-group">
            <label>Status</label>
            <input type="text" name="status" class="form-control" required>
        </div>
        <div class="form-group">
            <label>Remarks</label>
            <input type="text" name="remarks" class="form-control">
        </div>
        <div class="form-group">
            <label>Date</label>
            <input type="date" name="attendanced_date" class="form-control" required>
        </div>
        <button type="submit" class="btn btn-primary">Submit</button>
    </form>
</div>
@endsection
