@extends('layouts.app')
@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col mt-3">
                <p class="fw-bold fs-4">@lang('localizationkeys.TakeAttendance')</p>
                {{-- Class Filter Form --}}
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form action="{{ route('studentAttendance.create') }}" method="GET" class="">
                        <div class="row mb-3">
                            <div class="col-md-3">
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
                            <div class="col-md-3">
                                <label for="date" class="form-label">@lang('localizationkeys.SelectAttendanceDate'):</label>
                                <input type="text" id="attendance_date" name="date" class="form-control" autocomplete="off"
                                    value="{{ request('date', \Carbon\Carbon::now()->format('d/m/Y')) }}" required>
                            </div>
                            <div class="col d-flex justify-content-end align-items-end">
                                <button type="submit" class="btn btn-outline-primary ms-auto">
                                    @lang('localizationkeys.Search')</button>
                                <a href="{{ route('studentAttendance.index') }}" class="btn btn-outline-primary ms-4">
                                    @lang('localizationkeys.Back')
                                </a>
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
                                                $sectionId = $student->section_id;
                                            @endphp
                                            <span class="class-name">{{ $selectedClass ? $selectedClass->class_name : '' }}</span>
                                            <input type="hidden" class="class-id-value"
                                                value="{{ $selectedClass ? $selectedClass->id : '' }}">
                                            <input type="hidden" class="section-id-value" value="{{ $sectionId }}">
                                        </td>
                                        <td class="attendance-date">
                                            <span>{{ request('date') }}</span>
                                            <input type="hidden" class="attendance-date-value" value="{{ request('date') }}">
                                        </td>
                                        <td>
                                            <select class="form-select status-select">
                                                <option value="present">@lang('localizationkeys.Present')</option>
                                                <option value="halfdayabsent">@lang('localizationkeys.HalfDayAbsent')</option>
                                                <option value="fulldayabsent">@lang('localizationkeys.FullDayAbsent')</option>
                                                <option value="other">@lang('localizationkeys.Other')</option>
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
    </div>
    <script>
        function submitAttendance() {
            if (!confirm('Are you sure to take attendance?')) {
                return;
            }
            const table = document.getElementById('attendance-table');
            const rows = table.querySelectorAll('tbody tr');
            const attendances = [];
            rows.forEach(row => {
                const studentId = row.dataset.studentId;
                const status = row.querySelector('.status-select')?.value;
                const remarks = row.querySelector('.remarks-input')?.value ?? '';
                const classId = row.querySelector('.class-id-value')?.value;
                const attendanceDate = row.querySelector('.attendance-date-value')?.value;
                const sectionId = row.querySelector('.section-id-value')?.value;
             
                if (!studentId || !classId || !attendanceDate) {
                    return;
                }
                attendances.push({
                    student_id: Number(studentId),
                    class_id: Number(classId),
                    status: status,
                    remarks: remarks,
                    attendanced_date: attendanceDate,
                    section_id: sectionId ? Number(sectionId) : null
                });
            });

            if (attendances.length === 0) {
                alert('No attendance data found.');
                return;
            }

            fetch("{{ route('studentAttendance.store') }}", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "Accept": "application/json",
                    "X-CSRF-TOKEN": "{{ csrf_token() }}"
                },
                body: JSON.stringify({ attendances })
            })
                .then(async response => {
                    const data = await response.json();

                    if (!response.ok) {
                        throw data;
                    }
                    return data;
                })
                .then(data => {
                    alert(data.message);
                    window.location.href = "{{ route('studentAttendance.index') }}";
                })
                .catch(error => {
                    console.error(error);

                    let message = "Something went wrong while submitting attendance.";

                    if (error?.errors) {
                        message = Object.values(error.errors).flat().join('\n');
                    }
                    else if (error?.error) {
                        message = error.error;
                    }
                    else if (error?.message) {
                        message = error.message;
                    }

                    alert(message);
                });
        }

    $(function() {
    flatpickr("#attendance_date", {
            enableTime: false,
            dateFormat: "d/m/Y",
            defaultDate: '{{ old("attendance_date") }}'
        });
});
</script>
@endsection