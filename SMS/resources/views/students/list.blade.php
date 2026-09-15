@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2 " style="font-size: 14px">
                     @php
                        $role = Auth::user()->role;
                        $userRole = \App\Models\Role::where('name', $role)->first();
                    @endphp
                    <div class="col ps-4">
                        <p class=" mt-3 fw-bold" style="font-size: 20px">
                            @lang('localizationkeys.StudentList')
                        </p>
                        @include('session-messages')

                        <div class="mb-2 bg-white-10 p-3 " style="border-radius: 10px">
                            <form class="row align-items-center" id="filterForm" action="{{ route('student.list') }}"
                                method="GET">
                                {{-- Inactive Checkbox --}}
                                @if(Auth::check() && ($role == 'Admin' || ($userRole && $userRole->is_system_admin)))
                                <div class="col d-flex align-items-center justify-content-start mb-2 me-4 me-lg-1">
                                    <div class="form-check mb-0">
                                        <input class="form-check-input" type="checkbox" name="inactive_only"
                                            id="inactive_only" value="1" {{ request('inactive_only') ? 'checked' : '' }}
                                            onchange="submitFilterForm()">
                                        <label class="form-check-label ms-1" for="inactive_only">
                                            Include Inactive Students
                                        </label>
                                    </div>
                                </div>
                                @endif
                                <div class="row">
                                {{-- Class Dropdown --}}
                                <div class="col col-md-6 col-lg-2">
                                    <select onchange="onClassChange()" class="form-select" aria-label="Class"
                                        name="class_id" id="classSelect">
                                        @isset($school_classes)
                                            <option value="0" {{ request()->query('class_id') == 0 ? 'selected' : '' }}>
                                                @lang('localizationkeys.AllClasses')
                                            </option>
                                            @foreach ($school_classes as $school_class)
                                                <option value="{{ $school_class->id }}" {{ $school_class->id == request()->query('class_id') ? 'selected' : '' }}>
                                                    {{ $school_class->class_name }}
                                                </option>
                                            @endforeach
                                        @endisset
                                    </select>
                                </div>
                                <div class="col col-md-6 col-lg-2">
                                    <select onchange="submitFilterForm()" class="form-select" name="section_id"
                                        id="sectionSelect">
                                        <option value="">@lang('localizationkeys.AllSections')</option>
                                        @foreach ($sectionByClass as $section)
                                            <option value="{{ $section->id }}" {{ request()->query('section_id') == $section->id ? 'selected' : '' }}>
                                                {{ $section->section_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                </div>
                                {{-- Search Bar for Section --}}
                                <div class="col-12 col-md-6 col-lg-3 mt-2 mt-md-0 d-md-block">
                                    <div class="input-group">
                                        <span class="input-group-text bg-white border-end-0">
                                            <i class="fa-solid fa-magnifying-glass " style="color: grey"></i>
                                        </span>
                                        <input type="text" class="form-control border-start-0" id="sectionSearchInput"
                                            name="search" placeholder="Type and search by ID and Name ..." value="{{ request('search') }}"
                                            autocomplete="off" />
                                    </div>
                                </div>
                                <div class="col d-flex justify-content-lg-end justify-content-start mt-2 mt-lg-0" style="margin-right: -20px">
                                    <div class="row">
                                        @if (Auth::check() && Auth::user()->role == 'Admin' || (Auth::check() && $userRole && $userRole->is_system_admin))
                                            <div
                                                class="col-12 d-flex gap-1 gap-md-3 gap-lg-0 justify-content-start justify-content-lg-end mt-3 mt-lg-0 align-items-center">
                                                {{-- <div class="col mt-2 mt-md-0 d-md-block"> --}}
                                                    @can('edit users')
                                                        <a href="{{ route('student.studentDataMigration') }}"
                                                            class="btn btn-outline-primary btn me-lg-3 me-0">
                                                            @lang('localizationkeys.StudentDataMigration')
                                                        </a>
                                                    @endcan
                                                    {{--
                                                </div> --}}
                                                <a href="{{ route('student.create') }}" class="btn btn-outline-primary btn">
                                                    @lang('localizationkeys.AddNew')
                                                </a>
                                            </div>
                                        @endif
                                    </div>
                                </div>
                                </div>
                            </form>
                            {{-- Wrap the table in a container for dynamic replacement --}}
                            <div id="studentTableContainer" class="bg-white card border shadow-sm p-3 mt-3">
                                <div class="card-body table-responsive">
                                    <table class="table">
                                        <thead>
                                            <tr>
                                                <th scope="col" class="text-end ">@lang('localizationkeys.No')</th>
                                                <th scope="col">@lang('localizationkeys.Name')</th>
                                                <th scope="col">@lang('localizationkeys.StudentId')</th>
                                                <th scope="col">@lang('localizationkeys.Class')</th>
                                                <th scope="col">@lang('localizationkeys.UserName')</th>
                                                <th scope="col">@lang('localizationkeys.Phone')</th>
                                                <th scope="col">@lang('localizationkeys.Actions')</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            @forelse ($studentList as $index => $student)
                                                <tr>
                                                    <th scope="row">{{ $studentList->firstItem() + $index }}</th>
                                                    <td><a href="{{ route('student.profile', ['id' => $student->student->id]) }}"
                                                            role="button"
                                                            class="text-decoration-none link-dark">{{ $student->student->first_name }}
                                                        </a></td>
                                                    <th scope="row">{{ $student->id_card_number }}</th>
                                                    <th scope="row">{{ $student->schoolClass->class_name ?? 'N/A' }}</th>
                                                    <td>{{ $student->student->username }}</td>
                                                    <td>{{ $student->student->phone }}</td>
                                                    <td>
                                                        
                                                        <div class="btn-group" role="group">
                                                            <a href="{{ route('studentAttendance.showAttendanceById', ['id' => $student->student->id]) }}"
                                                                role="button" class="btn btn-sm btn-outline-primary">
                                                                @lang('localizationkeys.Attendance')</a>
                                                            <a href="{{ route('student.profile', ['id' => $student->student->id]) }}"
                                                                role="button" class="btn btn-sm btn-outline-primary">
                                                                @lang('localizationkeys.Profile')</a>
                                                            <a href="{{route('export-cpr.index', ['id' => $student->student->id]) }}"
                                                                role="button" class="btn btn-sm btn-outline-primary">
                                                                @lang('localizationkeys.ReportCard')</a>
                                                                 @if(
                                                                    Auth::check() && 
                                                                    (
                                                                        Auth::user()->role == 'Admin' || 
                                                                        ($userRole && $userRole->is_system_admin) || 
                                                                        Auth::user()->can('edit users')
                                                                    )
                                                                )                                                    
                                                                <a href="{{ route('student.edit', ['id' => $student->student->id]) }}"
                                                                    role="button" class="btn btn-sm btn-outline-primary">
                                                                    @lang('localizationkeys.Edit')</a>
                                                                <form
                                                                    action="{{ route('student.destroy', ['id' => $student->student->id]) }}"
                                                                    method="POST" style="display:inline;"
                                                                    onsubmit="return confirm('Are you sure you want to delete this student?');">
                                                                    @csrf
                                                                    @method('DELETE')
                                                                    <button type="submit" class="btn btn-sm btn-outline-danger">
                                                                        @lang('localizationkeys.Delete')</button>
                                                                </form>
                                                            @endcan
                                                        </div>
                                                    </td>
                                                </tr>
                                            @empty
                                                <tr>
                                                    <td colspan="7" class="text-center text-muted">
                                                        @lang('localizationkeys.NoDataFound')
                                                    </td>
                                                </tr>
                                            @endforelse
                                        </tbody>
                                    </table>
                                </div>
                                @if ($studentList->count() > 0)
                                <div class="d-flex mx-3 flex-wrap justify-content-md-between justify-content-center align-items-center">

                                    <p class="fw-bold mb-0">
                                        @lang('localizationkeys.Total'):
                                        <span class="text">
                                            {{ $studentList->total() }}
                                        </span>
                                        @lang('localizationkeys.Students')
                                    </p>

                                    {{ $studentList->appends(request()->query())->links() }}

                                </div>
                                @endif
                            </div>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const searchInput = document.getElementById('sectionSearchInput');
            let debounceTimer;

            searchInput.addEventListener('keyup', function (e) {
                clearTimeout(debounceTimer);

                if (e.key === 'Enter') {
                    // On Enter key, submit form normally as fallback
                    this.form.submit();
                }
            });
            // Focus on input after page reload
            if (searchInput.value) {
                searchInput.focus();
                // Move cursor to the end
                const val = searchInput.value;
                searchInput.value = '';
                searchInput.value = val;
            }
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
           document.getElementById('filterForm').submit();
        }
    </script>
@endsection