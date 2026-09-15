@extends('layouts.app')
@section('content')
<div class="container">
    <h1>Edit Attendance</h1>
    <form action="{{ route('attendance.update', $attendance->id) }}" method="POST">
        @csrf
        @method('PUT')
        <div class="form-group">
            <label>Student ID</label>
            <input type="number" name="student_id" class="form-control" value="{{ $attendance->student_id }}" required>
        </div>
        <div class="form-group">
            <label>Class ID</label>
            <input type="number" name="class_id" class="form-control" value="{{ $attendance->class_id }}" required>
        </div>
        <div class="form-group">
            <label>Session ID</label>
            <input type="number" name="session_id" class="form-control" value="{{ $attendance->session_id }}" required>
        </div>
        <div class="form-group">
            <label>Status</label>
            <input type="text" name="status" class="form-control" value="{{ $attendance->status }}" required>
        </div>
        <div class="form-group">
            <label>Remarks</label>
            <input type="text" name="remarks" class="form-control" value="{{ $attendance->remarks }}">
        </div>
        <div class="form-group">
            <label>Date</label>
            <input type="date" name="attendanced_date" class="form-control" value="{{ $attendance->attendanced_date }}" required>
        </div>
        <button type="submit" class="btn btn-primary">Update</button>
    </form>
</div>
@endsection
