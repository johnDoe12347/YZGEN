@extends('layouts.app')
@section('content')
<div class="container">
    <h1>Attendance Details</h1>
    <ul class="list-group">
        <li class="list-group-item"><strong>ID:</strong> {{ $attendance->id }}</li>
        <li class="list-group-item"><strong>Student ID:</strong> {{ $attendance->student_id }}</li>
        <li class="list-group-item"><strong>Class ID:</strong> {{ $attendance->class_id }}</li>
        <li class="list-group-item"><strong>Session ID:</strong> {{ $attendance->session_id }}</li>
        <li class="list-group-item"><strong>Status:</strong> {{ $attendance->status }}</li>
        <li class="list-group-item"><strong>Remarks:</strong> {{ $attendance->remarks }}</li>
        <li class="list-group-item"><strong>Date:</strong> {{ $attendance->attendanced_date }}</li>
    </ul>
    <a href="{{ route('attendance.index') }}" class="btn btn-secondary mt-3">Back to List</a>
</div>
@endsection
