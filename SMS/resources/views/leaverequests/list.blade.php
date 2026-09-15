@extends('layouts.app')

@section('content')

<div class="container-fluid">
    <div class="row justify-content-start">

        @include('layouts.left-menu')

        <div class="col-lg-10 col-xl-10 col-xxl-10">

            <div class="p-3">

                <h4>Leave Request List</h4>

                {{-- SUCCESS / ERROR --}}
                @if(session('success'))
                    <div class="alert alert-success">{{ session('success') }}</div>
                @endif

                @if(session('error'))
                    <div class="alert alert-danger">{{ session('error') }}</div>
                @endif

                {{-- CREATE --}}
                @if(auth()->user()->role === 'Student')
                    <a href="{{ route('leaverequests.create') }}" class="btn btn-primary mb-3">
                        Create Leave Request
                    </a>
                @endif

                {{-- FILTER --}}
                <form method="GET" class="mb-3">

                    <div class="row g-2">

                        <div class="col-md-3">
                            <label class="form-label">Grade</label>
                            <select name="class_id" class="form-control">
                                <option value="">All Grades</option>
                                @foreach($school_classes ?? [] as $class)
                                    <option value="{{ $class->id }}"
                                        {{ request('class_id') == $class->id ? 'selected' : '' }}>
                                        {{ $class->class_name }}
                                    </option>
                                @endforeach
                            </select>
                        </div>

                        <div class="col-md-3">
                            <label class="form-label">Student Name</label>
                            <input type="text"
                                   name="student_name"
                                   class="form-control"
                                   value="{{ request('student_name') }}"
                                   placeholder="Search student">
                        </div>

                        <div class="col-md-2">
                            <label class="form-label">From Date</label>
                            <input type="date"
                                   name="from_date"
                                   class="form-control"
                                   value="{{ request('from_date') }}">
                        </div>

                        <div class="col-md-2">
                            <label class="form-label">To Date</label>
                            <input type="date"
                                   name="to_date"
                                   class="form-control"
                                   value="{{ request('to_date') }}">
                        </div>

                        <div class="col-md-2">
                            <label class="form-label d-block">&nbsp;</label>
                            <button type="submit" class="btn btn-primary w-100">
                                Search
                            </button>
                        </div>

                    </div>
                </form>

                <table class="table table-bordered">

                    <thead>
                        <tr>
                            <th>#</th>
                            <th>Student</th>
                            <th>Grade</th>
                            <th>Teacher</th>
                            <th>Total Days</th>
                            <th>Type</th>
                            <th>Behavior</th>
                            <th>From Date</th>
                            <th>To Date</th>
                            <th>Reason</th>
                            <th>Teacher Remark</th>
                            <th>Status</th>
                            <th>Action</th>
                        </tr>
                    </thead>

                    <tbody>
                        @forelse($leaveRequests as $key => $leave)
                            <tr>
                                <td>{{ $leaveRequests->firstItem() + $key }}</td>

                                <td>{{ $leave->student->first_name ?? '-' }}</td>
                                <td>{{ $leave->class->class_name ?? '-' }}</td>
                                <td>{{ $leave->teacher->first_name ?? '-' }}</td>

                                <td>{{ $leave->total_leave_days }}</td>

                                <td>{{ $leave->leave_type }}</td>
                                <td>{{ $leave->leave_day_behavior }}</td>

                                <td>{{ $leave->from_date }}</td>
                                <td>{{ $leave->to_date }}</td>

                                <td>{{ $leave->reason ?? '-' }}</td>

                                <td>{{ $leave->teacher_remark ?? '-' }}</td>

                                <td>
                                    @if($leave->status == 'Pending')
                                        <span class="badge bg-warning">Pending</span>
                                    @elseif($leave->status == 'Approved')
                                        <span class="badge bg-success">Approved</span>
                                    @else
                                        <span class="badge bg-danger">Rejected</span>
                                    @endif
                                </td>

                                <td>

                                    @if(auth()->user()->role === 'Teacher')
                                        <a href="{{ route('leaverequests.show', $leave->id) }}"
                                           class="btn btn-info btn-sm">
                                            View
                                        </a>
                                    @endif

                                    @if(auth()->user()->role === 'Student')

                                        @if($leave->status == 'Approved')
                                            <button class="btn btn-secondary btn-sm" disabled>
                                                Edit
                                            </button>
                                        @else
                                            <a href="{{ route('leaverequests.edit', $leave->id) }}"
                                               class="btn btn-primary btn-sm">
                                                Edit
                                            </a>
                                        @endif

                                    @endif

                                    @if(auth()->user()->role === 'Admin')
                                        <form action="{{ route('leaverequests.destroy', $leave->id) }}"
                                              method="POST"
                                              style="display:inline-block;"
                                              onsubmit="return confirm('Delete this request?')">
                                            @csrf
                                            @method('DELETE')
                                            <button class="btn btn-danger btn-sm">
                                                Delete
                                            </button>
                                        </form>
                                    @endif
                                </td>
                            </tr>
                        @empty
                            <tr>
                                <td colspan="13" class="text-center">
                                    No leave requests found
                                </td>
                            </tr>
                        @endforelse
                    </tbody>
                </table>
                {{ $leaveRequests->appends(request()->query())->links() }}
            </div>
            @include('layouts.footer')
        </div>
    </div>
</div>

@endsection