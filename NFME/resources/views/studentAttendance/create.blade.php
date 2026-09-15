@extends('layouts.app')
@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col mt-3">
                <p class="fw-bold fs-4">@lang('localizationkeys.TakeAttendance')</p>
                {{-- Class Filter Form --}}
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form action="{{ route('studentAttendance.create') }}" method="GET" class="mb-3">
                        <div class="row align-items-end">
                            <div class="col-md-4">
                                <label for="class_id" class="form-label">@lang('localizationkeys.SelectClass'):</label>
                                <select class="form-select" name="class_id" required>
                                    <option value="">@lang('localizationkeys.SelectClass')</option>
                                    @foreach ($school_classes as $school_class)
                                        <option value="{{ $school_class->id }}" {{ request('class_id') == $school_class->id ? 'selected' : '' }}>
                                            {{ $school_class->class_name }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>
                            <div class="col-md-4">
                                <label for="date" class="form-label">@lang('localizationkeys.SelectAttendanceDate'):</label>
                                <input type="date" name="date" class="form-control"
                                    value="{{ request('date', now()->toDateString()) }}">
                            </div>

                            <div class=" col-md-2 d-flex d-md-block mt-2 mt-md-0">
                                <button type="submit" class="btn btn-outline-primary ms-auto"><i
                                        class="fa-solid fa-magnifying-glass" style="font-size: 13px"></i>
                                    @lang('localizationkeys.Search')</button>
                            </div>
                        </div>
                    </form>
                    {{-- Attendance Table --}}
                    @if(isset($students) && count($students) > 0)
                        <table class="table table-bordered bg-white" id="attendance-table">
                            <thead>
                                <tr>
                                    <th>#</th>
                                    <th>@lang('localizationkeys.StudentName')</th>
                                    <th>@lang('localizationkeys.Class')</th>
                                    <th>@lang('localizationkeys.AttendanceDate')</th>
                                    <th>@lang('localizationkeys.Status')</th>
                                    <th>@lang('localizationkeys.Remarks')</th>
                                </tr>
                            </thead>
                            <tbody>
                                @foreach($students as $index => $student)
                                    <tr data-student-id="{{ $student->student_id }}">
                                        <td scope="row">{{ $index + 1 }}</td>
                                        <td>{{ $student->student->first_name }}</td>
                                        <td class="class-id">
                                            @php
                                                $selectedClass = $school_classes->firstWhere('id', request('class_id'));
                                            @endphp
                                            <span class="class-name">{{ $selectedClass ? $selectedClass->class_name : '' }}</span>
                                            <input type="hidden" class="class-id-value"
                                                value="{{ $selectedClass ? $selectedClass->id : '' }}">
                                        </td>
                                        <td class="attendance-date">
                                            <span>{{ request('date') }}</span>
                                            <input type="hidden" class="attendance-date-value" value="{{ request('date') }}">
                                        </td>
                                        <td>
                                            <select class="form-select status-select">
                                                <option value="present">@lang('localizationkeys.Present')</option>
                                                <option value="absent">@lang('localizationkeys.Absent')</option>
                                                <option value="leave">@lang('localizationkeys.Leave')</option>
                                                <option value="other">@lang('localizationkeys.Leave')</option>
                                            </select>
                                        </td>
                                        <td><input type="text" class="form-control remarks-input"></td>
                                    </tr>
                                @endforeach
                            </tbody>
                        </table>
                        <button class="btn btn-primary" onclick="submitAttendance()"
                            id='takeAttendance'>@lang('localizationkeys.TakeAttendance')</button>
                    @endif
                </div>
            </div>
        </div>
    </div>
    <script>
        function submitAttendance() {
            if (!confirm('Are you sure to take attendance on it?')) {
                return;
            }
            const table = document.getElementById('attendance-table');
            const rows = table.querySelectorAll('tbody tr');
            const attendances = [];
            rows.forEach(row => {
                const studentId = row.getAttribute('data-student-id');
                const status = row.querySelector('.status-select').value;
                const remarks = row.querySelector('.remarks-input').value;
                const class_id = row.querySelector('.class-id-value').value;
                const attendanced_date = row.querySelector('.attendance-date-value').value;
                // Create attendance object
                const attendance = {
                    student_id: parseInt(studentId),
                    class_id: parseInt(class_id),
                    status: status,
                    remarks: remarks,
                    attendanced_date: attendanced_date
                };
                attendances.push(attendance);
            });
            fetch("{{ route('studentAttendance.store') }}", {
                method: "POST",
                headers: {
                    'Content-Type': 'application/json',
                    'X-CSRF-TOKEN': '{{ csrf_token() }}',
                    'Accept': 'application/json'
                },
                body: JSON.stringify(attendances)
            })
                .then(response => {
                    if (!response.ok) {
                        return response.json().then(err => { throw err; });
                    }
                    return response.json();
                })
                .then(data => {
                    alert(data.message || "Attendance saved successfully!");
                    // Optionally redirect or reset the form
                    window.location.href = "{{ route('studentAttendance.index') }}";
                })
                .catch(error => {
                    console.error("Error:", error);
                    let message = "Something went wrong while submitting attendance.";
                    if (error?.errors) {
                        message = Object.values(error.errors).flat().join('\n');
                    }
                    alert(message);
                });
        }
    </script>
@endsection