@extends('layouts.app')

@section('content')
    <script src="{{ asset('js/masonry.pkgd.min.js') }}"></script>
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col">
                        <h1 class="display-6 mb-3">
                            <i class="bi bi-tools"></i> @lang('localizationkeys.AcademicSettings')
                        </h1>
                        @include('session-messages')
                        <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                            <div class="mb-4">
                                <div class="row" data-masonry='{"percentPosition": true }'>
                                    @if ($latest_school_session_id == $current_school_session_id)
                                        <div class="col-md-6 col-lg-4 mb-4">
                                            <div class="p-3 border bg-light shadow-sm">
                                                <h6>@lang('localizationkeys.CreateSession'):
                                                    <sup><i class="bi bi-asterisk text-danger"></i></sup></h6>
                                                <form action="{{ route('session.store') }}" method="POST"  id="sessionForm">
                                                    @csrf
                                                    <div class="mb-3">
                                                        <input type="text" class="form-control form-control-sm"
                                                            placeholder="2021 - 2022(yyyy-yyyy)" aria-label="Current Session"
                                                            name="session_name" required>
                                                    </div>
                                                    <button class="btn btn-sm btn-outline-primary" type="submit"> @lang('localizationkeys.Create')
                                                    </button>
                                                </form>
                                            </div>
                                        </div>
                                    @endif
                                    {{-- <div class="col-md-6 col-lg-4 mb-4">
                                        <div class="p-3 border bg-light shadow-sm">
                                            <h6>@lang('localizationkeys.BrowseBySession'):
                                                <sup><i class="bi bi-asterisk text-danger"></i></sup>
                                            </h6>
                                           
                                        </div>
                                    </div> --}}
                                    @if ($latest_school_session_id == $current_school_session_id)
                                            <div class="col-md-6 col-lg-4 mb-4">
                                            <div class="p-3 border bg-light shadow-sm">
                                                <h6>@lang('localizationkeys.CreateSemester')</h6>
                                                <form action="{{ route('session.browse') }}" method="POST" id="setsessionForm">
                                                @csrf
                                                <div class="mb-3">
                                                    <select class="form-select form-select-sm" aria-label=".form-select-sm"
                                                        name="session_id" required onchange="this.form.submit()">

                                                        @isset($school_sessions)
                                                            @foreach ($school_sessions as $school_session)
                                                                <option value="{{ $school_session->id }}"
                                                                    {{ $school_session->id == $current_school_session_id ? 'selected' : '' }}>
                                                                    {{ $school_session->session_name }}
                                                                </option>
                                                            @endforeach
                                                        @endisset
                                                    </select>
                                                </div>
                                            </form>
                                                <form action="{{ route('semester.store') }}" method="POST" id='academicperiodcreate'>
                                                    @csrf
                                                    <input type="hidden" name="session_id" value="{{ $current_school_session_id }}">
                                                    <div class="mt-2">
                                                        <p>@lang('localizationkeys.SemesterName')<sup><i class="bi bi-asterisk text-danger"></i></sup></p>
                                                        <input type="text" class="form-control form-control-sm"    placeholder="Type Academic Period Name" aria-label="Academic period name" value="{{ old('semester_name', $academicperiodname) }}" name="semester_name" required>
                                                    </div>
                                                    <div class="mt-2">
                                                        <label for="start_date" class="form-label">@lang('localizationkeys.StartDate')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                                        <input type="text" id="start_date" class="my-form-control" name="start_date" value="{{ old('start_date', isset($startDate) ? \Carbon\Carbon::parse($startDate)->format('d/m/Y') : '') }}"  placeholder="DD/MM/YYYY" required>
                                                    </div>

                                                    <div class="mt-2">
                                                        <label for="end_date" class="form-label">@lang('localizationkeys.EndDate')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                                        <input type="text" id="end_date" class="my-form-control" name="end_date"
                                                            value="{{ old('end_date', isset($endDate) ? \Carbon\Carbon::parse($endDate)->format('d/m/Y') : '') }}"
                                                            placeholder="DD/MM/YYYY" required>
                                                    </div>

                                                    <button type="submit" class="mt-3 btn btn-sm btn-outline-primary">
                                                        @lang('localizationkeys.Create')
                                                    </button>

                                                    @php
                                                        $hasAcademicPeriod = $academic_period && $academic_period->start_date && $academic_period->end_date;
                                                    @endphp
                                                    <a href="{{ $hasAcademicPeriod ? route('academics.view') : '#' }}"
                                                    class="mt-3 btn btn-sm btn-outline-secondary {{ !$hasAcademicPeriod ? 'disabled' : '' }}"
                                                    {{ !$hasAcademicPeriod ? 'tabindex=-1 aria-disabled=true' : '' }}>
                                                        @lang('localizationkeys.View')
                                                    </a>
                                                </form>
                                            </div>
                                        </div>
                                        {{-- Hidden it we don't need attendance by section/course option --}}
                                        <div hidden class="col-md-6 col-lg-4 mb-4">
                                            <div class="p-3 border bg-light shadow-sm">
                                                <h6>@lang('localizationkeys.AttendanceType')</h6>
                                                <p class="text-danger">
                                                    <small><i class="bi bi-exclamation-diamond-fill me-2"></i>
                                                        @lang('localizationkeys.SemesterNote')</small>
                                                </p>
                                                <form action="{{ route('attatndence.update') }}" method="POST">
                                                    @csrf
                                                    <div class="form-check">
                                                        <input class="form-check-input" type="radio" name="attendance_type"
                                                            id="attendance_type_section" value="section" checked>
                                                        <label class="form-check-label" for="attendance_type_section">
                                                            @lang('localizationkeys.AttendanceBySection')
                                                        </label>
                                                    </div>
                                                    <div class="form-check">
                                                        <input class="form-check-input" type="radio" name="attendance_type"
                                                            id="attendance_type_course" value="course">
                                                        <label class="form-check-label" for="attendance_type_course">
                                                            @lang('localizationkeys.AttendanceBySubject')
                                                        </label>
                                                    </div>
                                                    <button type="submit" class="mt-3 btn btn-sm btn-outline-primary">@lang('localizationkeys.Save')</button>
                                                </form>
                                            </div>
                                        </div>
                                        <div class="col-md-6 col-lg-4 mb-4">
                                            <div class="p-3 border bg-light shadow-sm">
                                                <h6>@lang('localizationkeys.CreateClassGrade'):
                                                      <sup><i class="bi bi-asterisk text-danger"></i></sup>
                                                </h6>
                                                <form action="{{ route('class.store') }}" method="POST">
                                                    @csrf
                                                    <input type="hidden" name="session_id"
                                                        value="{{$current_school_session_id}}">
                                                    <div class="mb-3">
                                                        <input type="text" class="form-control form-control-sm"
                                                            name="class_name" placeholder="Class/Grade name"
                                                            aria-label="Class/Grade name" required>
                                                    </div>
                                                    <div class="mb-3">
                                                        <p class="mt-2">@lang('localizationkeys.FeesType'):<sup><i
                                                                    class="bi bi-asterisk text-danger"></i></sup></p>
                                                        <select class="form-select form-select-sm" name="class_fees_type"
                                                            aria-label=".form-select-sm" required>
                                                            <option value="Monthly">@lang('localizationkeys.Monthly')</option>
                                                            <option value="TheWholeYear">@lang('localizationkeys.TheWholeYear')
                                                            </option>
                                                        </select>
                                                    </div>
                                                    <div class="mb-3">
                                                        <input type="number" class="form-control form-control-sm"
                                                            name="class_fees" placeholder="Amount for class fees"
                                                            aria-label="Class fees" required>
                                                    </div>
                                                    <div class="mb-3">
                                                        <input type="number" class="form-control form-control-sm"
                                                            name="ferry_take_fees" placeholder="Amount for Ferry Take Fees"
                                                            aria-label="Class fees" required>
                                                    </div>
                                                    <div class="mb-3">
                                                        <input type="number" class="form-control form-control-sm"
                                                            name="hostel_stay_fees" placeholder="Amount for Hostel Stay Fees"
                                                            aria-label="Class fees" required>
                                                    </div>
                                                    <div class="mb-3">
                                                        <p class="mt-2">@lang('localizationkeys.FeesDueDays')<sup><i class="bi bi-asterisk text-danger"></i></sup></p>
                                                        <select class="form-select form-select-sm" name="class_fees_due_day"
                                                            aria-label=".form-select-sm" required>
                                                            <option value="15th">@lang('localizationkeys.HalfMonth')</option>
                                                            <option value="end_of_month">@lang('localizationkeys.EndOfMonth')
                                                            </option>
                                                        </select>
                                                    </div>
                                                    <button class="btn btn-sm btn-outline-primary" type="submit"> @lang('localizationkeys.Create')</button>
                                                </form>
                                            </div>
                                        </div>
                                        <div class="col-md-6 col-lg-4 mb-4">
                                            <div class="p-3 border bg-light shadow-sm">
                                                <h6>@lang('localizationkeys.CreateSection'):
                                                      <sup><i class="bi bi-asterisk text-danger"></i></sup>
                                                </h6>
                                                <form action="{{ route('section.store') }}" method="POST">
                                                    @csrf
                                                    <input type="hidden" name="session_id"
                                                        value="{{$current_school_session_id}}">
                                                    <div class="mb-3">
                                                        <input class="form-control form-control-sm" name="section_name"
                                                            type="text" placeholder="Section name" required>
                                                    </div>
                                                    <div class="mb-3">
                                                        <input class="form-control form-control-sm" name="room_no" type="text"
                                                            placeholder="Room No." required>
                                                    </div>
                                                    <div>
                                                        <p>@lang('localizationkeys.AssignSectionToClass')</p>
                                                        <select class="form-select form-select-sm" aria-label=".form-select-sm"
                                                            name="class_id" required>
                                                            @isset($school_classes)
                                                            <option selected disabled>@lang('localizationkeys.SelectClass')</option>
                                                                @foreach ($school_classes as $school_class)
                                                                    <option value="{{$school_class->id}}">{{$school_class->class_name}}
                                                                    </option>
                                                                @endforeach
                                                            @endisset
                                                        </select>
                                                    </div>
                                                    <button type="submit" class="mt-3 btn btn-sm btn-outline-primary"> @lang('localizationkeys.Save')</button>
                                                </form>
                                            </div>
                                        </div>
                                        <div class="col-md-6 col-lg-4 mb-4">
                                            <div class="p-3 border bg-light shadow-sm">
                                                <h6>@lang('localizationkeys.CreateSubject')</h6>
                                                <form action="{{ route('course.store') }}" method="POST">
                                                    @csrf
                                                    <input type="hidden" name="session_id"
                                                        value="{{$current_school_session_id}}">
                                                    <div class="mb-1">
                                                        <input type="text" class="form-control form-control-sm"
                                                            name="course_name" placeholder="Subject/Course name"
                                                            aria-label="Subject/Course name" required>
                                                    </div>
                                                    <div class="mb-3">
                                                        <p class="mt-2">@lang('localizationkeys.CourseType')<sup><i class="bi bi-asterisk text-danger"></i></sup></p>
                                                        <select class="form-select form-select-sm" name="course_type"
                                                            aria-label=".form-select-sm" required>
                                                            <option value="Core">@lang('localizationkeys.Core')</option>
                                                            <option value="Morning">@lang('localizationkeys.Morning')</option>
                                                            <option value="Evening">@lang('localizationkeys.Evening')</option>
                                                            <option value="Optional">@lang('localizationkeys.Optional')</option>
                                                        </select>
                                                    </div>
                                                    <div class="mb-3">
                                                        <p>@lang('localizationkeys.AssignToSemester')<sup><i class="bi bi-asterisk text-danger"></i></sup>
                                                        </p>
                                                        <select class="form-select form-select-sm" aria-label=".form-select-sm"
                                                            name="semester_id" required>
                                                            @isset($semesters)
                                                                @foreach ($semesters as $semester)
                                                                    <option value="{{$semester->id}}">{{$semester->semester_name}}
                                                                    </option>
                                                                @endforeach
                                                            @endisset
                                                        </select>
                                                    </div>
                                                    <div class="mb-3">
                                                        <p>@lang('localizationkeys.AssignToClass')<sup><i class="bi bi-asterisk text-danger"></i></sup>
                                                        </p>
                                                        <select class="form-select form-select-sm" aria-label=".form-select-sm"
                                                            name="class_id" required>
                                                            @isset($school_classes)
                                                                @foreach ($school_classes as $school_class)
                                                                    <option value="{{$school_class->id}}">{{$school_class->class_name}}
                                                                    </option>
                                                                @endforeach
                                                            @endisset
                                                        </select>
                                                    </div>
                                                    <button class="btn btn-sm btn-outline-primary" type="submit">@lang('localizationkeys.Create')</button>
                                                </form>
                                            </div>
                                        </div>
                                        {{-- <div class="col-md-6 col-lg-4 mb-4">
                                            <div class="p-3 border bg-light shadow-sm">
                                                <h6>@lang('localizationkeys.AssignTeacher')</h6>
                                                <form action="{{ route('teacher.assign') }}" method="POST">
                                                    @csrf
                                                    <input type="hidden" name="session_id"
                                                        value="{{$current_school_session_id}}">
                                                    <div class="mb-3">
                                                        <p class="mt-2">@lang('localizationkeys.SelectTeacher'):<sup><i class="bi bi-asterisk text-danger"></i></sup></p>
                                                        <select class="form-select form-select-sm" aria-label=".form-select-sm"
                                                            name="teacher_id" required>
                                                            @isset($teachers)
                                                                @foreach ($teachers as $teacher)
                                                                    <option value="{{$teacher->id}}">{{$teacher->first_name}}</option>
                                                                @endforeach
                                                            @endisset
                                                        </select>
                                                    </div>
                                                    <div class="mb-3">
                                                        <p>@lang('localizationkeys.AssignToSemester')<sup><i class="bi bi-asterisk text-danger"></i></sup>
                                                        </p>
                                                        <select class="form-select form-select-sm" aria-label=".form-select-sm"
                                                            name="semester_id" required>
                                                            @isset($semesters)
                                                                @foreach ($semesters as $semester)
                                                                    <option value="{{$semester->id}}">{{$semester->semester_name}}
                                                                    </option>
                                                                @endforeach
                                                            @endisset
                                                        </select>
                                                    </div>
                                                    <div>
                                                        <p>@lang('localizationkeys.AssignToClass')<sup><i class="bi bi-asterisk text-danger"></i></sup>
                                                        </p>
                                                        <select id="inputAssignToClass" class="form-select form-select-sm"
                                                            aria-label=".form-select-sm" name="class_id" required>
                                                            @isset($school_classes)
                                                                <option selected disabled>@lang('localizationkeys.SelectClass')
                                                                </option>
                                                                @foreach ($school_classes as $school_class)
                                                                    <option value="{{$school_class->id}}">{{$school_class->class_name}}
                                                                    </option>
                                                                @endforeach
                                                            @endisset
                                                        </select>
                                                    </div>

                                                        <input type="hidden" name="section_id" value="1">

                                                    <div>
                                                        <p class="mt-2">@lang('localizationkeys.AssignToSubject')<sup><i class="bi bi-asterisk text-danger"></i></sup></p>
                                                        <select class="form-select form-select-sm" id="course-select"
                                                            name="course_id" required>
                                                            <option selected disabled>@lang('localizationkeys.ChooseSubject')
                                                            </option>
                                                        </select>
                                                    </div>

                                                    <div class="form-check mt-3">
                                                         <input type="hidden" name="is_main_on_class_subject" value="0">
                                                        <input class="form-check-input"
                                                            type="checkbox"
                                                            name="is_main_on_class_subject"
                                                            id="is_main_on_class_subject"
                                                            value="1">
                                                        <label class="form-check-label" for="is_main_on_class_subject">
                                                            @lang('localizationkeys.MianOnClass')
                                                        </label>
                                                    </div>
                                                    <button type="submit" class="mt-3 btn btn-sm btn-outline-primary"> @lang('localizationkeys.Assign')</button>
                                                </form>
                                            </div>
                                        </div> --}}
                                        {{-- Hidden it we use this --}}
                                        <div class="col-md-6 col-lg-4 mb-4">
                                            <div hidden class="p-3 border bg-light shadow-sm">
                                                <h6>@lang('localizationkeys.AllowFinalMarks')</h6>
                                                <form action="{{ route('final.marks.submission.status.update') }}"
                                                    method="POST">
                                                    @csrf
                                                    <p class="text-danger">
                                                        <small><i class="bi bi-exclamation-diamond-fill me-2"></i>
                                                            @lang('localizationkeys.FinalMarksNote')</small>
                                                    </p>
                                                    <p class="text-primary">
                                                        <small><i class="bi bi-exclamation-diamond-fill me-2"></i>
                                                            @lang('localizationkeys.Disallow')</small>
                                                    </p>
                                                    <div class="form-check form-switch">
                                                        <input class="form-check-input" type="checkbox"
                                                            name="marks_submission_status" id="marks_submission_status_check">
                                                        <label class="form-check-label"
                                                            for="marks_submission_status_check"></label>
                                                    </div>
                                                    <button type="submit" class="mt-3 btn btn-sm btn-outline-primary"><i class="bi bi-check2"></i> @lang('localizationkeys.Save')</button>
                                                </form>
                                            </div>
                                        </div>
                                    @endif
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
      {{-- Confirmation Modal --}}
<div class="modal fade" id="confirmModal" tabindex="-1">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">

            <div class="modal-header">
                <h5 class="modal-title">@lang('localizationkeys.Confirmation')</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
            </div>

            <div class="modal-body" id="confirmMessage">
            </div>

            <div class="modal-footer">
                <button class="btn btn-secondary btn-sm action-btn" data-bs-dismiss="modal">
                    @lang('localizationkeys.ConfirmNo')
                </button>

                <button class="btn btn-primary btn-sm action-btn" id="confirmBtn">
                    @lang('localizationkeys.ConfirmYes')
                </button>
            </div>

        </div>
    </div>
</div>
    <script>
         document.addEventListener('DOMContentLoaded', function() {
            flatpickr("#start_date", {
                enableTime: false,
                dateFormat: "d/m/Y",
                defaultDate: "{{ old('start_date', \Carbon\Carbon::parse($startDate)->format('d/m/Y')) }}"
            });

            flatpickr("#end_date", {
                enableTime: false,
                dateFormat: "d/m/Y",
                defaultDate: "{{ old('end_date', \Carbon\Carbon::parse($endDate)->format('d/m/Y')) }}"
            });
        });
        $(document).ready(function () {
            $('#inputAssignToClass').change(function () {
                var classId = $(this).val();
                var url = '{{ route("get.sections.courses.by.classId") }}';
                url = url.replace(':classId', classId);
                $.ajax({
                    url: url,
                    type: 'GET',
                    data: { class_id: classId },
                    dataType: 'json',
                    success: function (response) {
                        // Populate sections
                        var sectionDropdown = $('#section-select');
                        sectionDropdown.empty().append($('<option>').text('Choose section').attr('value', ''));
                        if (response.sections) {
                            response.sections.forEach(function (section) {
                                sectionDropdown.append($('<option>').text(section.section_name).attr('value', section.id));
                            });
                        }
                        // Populate courses
                        var courseDropdown = $('#course-select');
                        courseDropdown.empty().append($('<option>').text('Choose subject/course').attr('value', ''));
                        if (response.courses) {
                            response.courses.forEach(function (course) {
                                courseDropdown.append($('<option>').text(course.course_name).attr('value', course.id));
                            });
                        }
                    },
                    error: function () {
                        console.error('Failed to fetch sections/courses.');
                    }
                });
            });
         
         
        });
    </script>
    <script>
document.addEventListener('DOMContentLoaded', function() {

    // Datepickers
    flatpickr("#start_date", {
        dateFormat: "d/m/Y",
        allowInput: true,
    });

    flatpickr("#end_date", {
        dateFormat: "d/m/Y",
        allowInput: true,
    });

    let modal = new bootstrap.Modal(document.getElementById('confirmModal'));
    let confirmBtn = document.getElementById('confirmBtn');
    let confirmMessage = document.getElementById('confirmMessage');
    let currentForm = null;

    function confirmForm(formId, message){
        let form = document.getElementById(formId);

        if(!form) return;

        form.addEventListener('submit', function(e){
            e.preventDefault();

            currentForm = form;
            confirmMessage.innerText = message;

            modal.show();
        });
    }

    confirmForm(
        'sessionForm',
        'Are you sure you want to create academic year?'
    );

    confirmForm(
        'setsessionForm',
        'Are you sure you want to set this academic year?'
    );

    confirmForm(
        'academicperiodcreate',
        'Are you sure you want to create academic semester?'
    );

    confirmBtn.addEventListener('click', function(){
        if(currentForm){
            currentForm.submit();
        }
    });

});
</script>
@endsection