@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3 ">
                <p class="fw-bold fs-4">Attendance List</p>

                {{-- Filter Form --}}
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form action="{{ route('studentAttendance.index') }}" method="GET" class="mb-3">
                        <div class="row align-items-end">
                            <div class="col-md-4 fs-6">
                                <label for="class_id" class="form-label">Filter by Class:</label>
                                <select class="form-select" name="class_id">
                                    <option value="">All Classes</option>
                                    @foreach($school_classes as $class)
                                        <option value="{{ $class->id }}" {{ request('class_id') == $class->id ? 'selected' : '' }}>
                                            {{ $class->class_name }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>

                            <div class="col-md-4 mt-2 mt-md-0">
                                <label for="date" class="form-label">Filter by Date:</label>
                                <input type="date" name="date" class="form-control" value="{{ request('date') }}">
                            </div>

                            <div class="col-md-4 mt-2 mt-md-0">
                                <button class="btn btn-outline-primary "><i class="fa-solid fa-magnifying-glass" style="font-size: 13px"></i> Search</button>

                                <a href="{{ route('studentAttendance.create') }}" class="btn btn-outline-primary"><i
                                                class="fa-solid fa-plus"></i> Take
                                    attendance</a>
                            </div>
                        </div>
                    </form>

                    {{-- Attendance Table --}}
                    <div class="table-responsive" >
                        <table class="table table-bordered table-hover mb-0 bg-white-10">
                            <thead class="table-light" style="position: sticky; top: 0; z-index: 1;">
                                <tr>
                                    <th>#</th>
                                    <th>Student Name</th>
                                    <th>Class/Grade</th>
                                    <th>Attendance Date</th>
                                    <th>Status</th>
                                    <th>Remarks</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                @forelse($attendances as $index => $attendance)
                                    <tr>
                                        <td>{{ $index + 1 }}</td>
                                        <td>{{ optional($attendance->student)->first_name ?? 'Unknown' }}</td>
                                        <td>{{ optional($attendance->class)->class_name ?? 'N/A' }}</td>
                                        <td>{{ \Carbon\Carbon::parse($attendance->attendanced_date)->format('Y-m-d') }}</td>
                                        <td>{{ ucfirst($attendance->status) }}</td>
                                        <td>{{ $attendance->remarks }}</td>
                                        <td>
                                            <a href="{{ route('studentAttendance.edit', $attendance->id) }}"
                                                class="btn btn-sm btn-outline-primary">Edit</a>
                                            <form action="{{ route('studentAttendance.delete', $attendance->id) }}"
                                                method="POST" class="d-inline"
                                                onsubmit="return confirm('Are you sure to delete?')">
                                                @csrf
                                                @method('DELETE')
                                                <button class="btn btn-sm btn-outline-danger">Delete</button>
                                            </form>
                                        </td>
                                    </tr>
                                @empty
                                    <tr>
                                        <td colspan="7" class="text-center">No records found.</td>
                                    </tr>
                                @endforelse
                            </tbody>
                        </table>
                        {{$attendances->links()}}
                    </div>
                </div>
            </div>
        </div>
    </div>
@endsection