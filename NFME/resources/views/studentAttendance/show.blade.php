@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row">
        @include('layouts.left-menu')

        <div class="col mt-3">
            <p class="fw-bold fs-4">Attendance List</p>

            {{-- Attendance Table --}}
            <table class="table table-bordered bg-white">
                <thead>
                    <tr>
                        <th>#</th>
                        <th>Student Name</th>
                        <th>Class/Grade</th>
                        <th>Attendance Date</th>
                        <th>Status</th>
                        <th>Remarks</th>
                    </tr>
                </thead>
                <tbody>
                    @forelse($attendances as $index=> $attendance)
                    <tr>
                        <td>{{ $index + 1 }}</td>
                        <td>{{ optional($attendance->student)->first_name ?? 'Unknown' }}</td>
                        <td>{{ optional($attendance->class)->class_name ?? 'N/A' }}</td>
                        <td>{{ \Carbon\Carbon::parse($attendance->attendanced_date)->format('Y-m-d') }}</td>
                        <td>{{ ucfirst($attendance->status) }}</td>
                        <td>{{ $attendance->remarks }}</td>
                    </tr>
                    @empty
                    <tr>
                        <td colspan="6" class="text-center">No records found.</td>
                    </tr>
                    @endforelse
                </tbody>
            </table>
        </div>
    </div>
</div>
@endsection