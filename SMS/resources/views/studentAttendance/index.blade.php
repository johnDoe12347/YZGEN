@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu') 
            <div class="col mt-3 ">
                <p class="fw-bold fs-4">@lang('localizationkeys.AttendanceList')</p>
                @include('session-messages')
                {{-- Filter Form --}}
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form action="{{ route('studentAttendance.index') }}" method="GET" class="mb-3">
                        <div class="row align-items-end">
                             <div class="col-md-6 col-lg-2  mt-2 mt-md-0">
                                <label for="date" class="form-label">@lang('localizationkeys.FilterbyDate'):</label>
                                <input type="text" placeholder="dd/mm/yyyy" id="attendance_date" autocomplete="off" name="date" class="form-control" value="{{ request('date') ?? now()->format('d/m/Y') }}">
                            </div>
                            <div class="col-md-6 col-lg-2  fs-6">
                                <label for="class_id" class="form-label">@lang('localizationkeys.FilterbyClass'):</label>
                                <select class="form-select" name="class_id" id="classSelect"  onchange="onClassChange()">
                                    <option value="">@lang('localizationkeys.AllClasses')</option>
                                    @foreach($school_classes as $class)
                                        <option value="{{ $class->id }}" {{ request('class_id') == $class->id ? 'selected' : '' }}>
                                            {{ $class->class_name }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>
                            <div class="col col-md-6 col-lg-2">
                                <label for="class_id" class="form-label">@lang('localizationkeys.FilterbySection'):</label>
                                <select class="form-select" name="section_id" id="sectionSelect">
                                    <option value="">@lang('localizationkeys.AllSections')</option>
                                    @foreach ($sectionByClass as $section)
                                        <option value="{{ $section->id }}" {{ request()->query('section_id') == $section->id ? 'selected' : '' }}>
                                            {{ $section->section_name }}
                                        </option>
                                        @endforeach
                                </select>
                            </div>
                            <div class="col d-flex justify-content-end mt-2 mt-lg-0">
                                <button class="btn btn-outline-primary me-2 me-lg-4"> @lang('localizationkeys.Search')</button>
                                <a href="{{ route('student.attendanceDataMigration') }}" class="me-2 btn btn-outline-primary">
                                    @lang('localizationkeys.TakeAttendanceMigrate')
                                </a>
                                <a href="{{ route('studentAttendance.create') }}" class=" me-2 btn btn-outline-primary">
                                    @lang('localizationkeys.TakeAttendance')
                                </a>
                            </div>
                        </div>
                    </form>
                    {{-- Attendance Table --}}
                    <div class="bg-white card border shadow-sm p-3 mt-3">
                    <div class=" card-body table-responsive">
                        <table class="table ">
                            <thead >
                                <tr>
                                    <th>#</th>
                                    <th>@lang('localizationkeys.StudentName')</th>
                                    <th>@lang('localizationkeys.Class')</th>
                                    <th>@lang('localizationkeys.AttendanceDate')</th>
                                    <th>@lang('localizationkeys.Status')</th>
                                    <th>@lang('localizationkeys.Remarks')</th>
                                    <th>@lang('localizationkeys.Actions')</th>
                                </tr>
                            </thead>
                            <tbody>
                                @forelse($attendances as $index => $attendance)
                                    <tr>
                                        <td>{{ $attendances->firstItem() + $index }}</td>
                                        <td>{{ optional($attendance->student)->first_name ?? 'Unknown' }}</td>
                                        <td>{{ optional($attendance->class)->class_name ?? 'N/A' }}</td>
                                        <td>{{ \Carbon\Carbon::parse($attendance->attendanced_date)->format('Y-m-d') }}</td>
                                        <td>{{ ucfirst($attendance->status) }}</td>
                                        <td>{{ $attendance->remarks }}</td>
                                        <td>
                                            <a href="{{ route('studentAttendance.edit', $attendance->id) }}"
                                                class="btn btn-sm btn-outline-primary">@lang('localizationkeys.Edit')</a>
                                            <form action="{{ route('studentAttendance.delete', $attendance->id) }}"
                                                method="POST" class="d-inline"
                                                onsubmit="return confirm('Are you sure to delete?')">
                                                @csrf
                                                @method('DELETE')
                                                <button class="btn btn-sm btn-outline-danger">@lang('localizationkeys.Delete')</button>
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
    </div>
    <script>
        $(document).ready(function() {
            flatpickr("#attendance_date", {
            enableTime: false,
            dateFormat: "d/m/Y",
            defaultDate: '{{ old("attendance_date") }}'
        });
        });
    </script>
    <script>
        function onClassChange() {
            const classId = document.getElementById('classSelect').value;
            const sectionSelect = document.getElementById('sectionSelect');
            // reset sections
            sectionSelect.innerHTML = `<option value="">@lang('localizationkeys.AllSections')</option>`;
            // if All Classes → submit directly
            if (!classId || classId == 0) {
                submitFilterForm();
                return;
            }
            fetch(`{{ route('sections.by.class') }}?class_id=${classId}`)
                .then(res => res.json())
                .then(sections => {
                    sections.forEach(section => {
                        const option = document.createElement('option');
                        option.value = section.id;
                        option.textContent = section.section_name;
                        sectionSelect.appendChild(option);
                    });
                })
                .finally(() => {
                    //  submit even if section is not chosen
                    submitFilterForm();
                });
        }
        function submitFilterForm() {
            doc document.getElementById('filterForm').submit();
        }
    </script>
@endsection