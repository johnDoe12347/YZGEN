@extends('layouts.app')

@section('content')
    <script src="{{ asset('js/masonry.pkgd.min.js') }}"></script>
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-3">
                    <div class="col ps-2">
                        <p class="fw-bold" style="font-size:20px">
                             @lang('localizationkeys.AcademicSettings')
                        </p>
                        @include('session-messages')
                        <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                            <div class="mb-4">
                                <div class="row" data-masonry='{"percentPosition": true }'>
                                    {{-- @if ($latest_school_session_id == $current_school_session_id) --}}
                                    <div class="col-md-4 mb-4">
                                        <div class="p-3 border bg-light shadow-sm">
                                            <h6>@lang('localizationkeys.CreateAcademicYear')</h6>
                                            <form action="{{ route('session.store') }}" method="POST" id="sessionForm">
                                                @csrf
                                                <div class="mb-3">
                                                    <input type="text" class="my-form-control form-control-sm"
                                                        placeholder="eg: 2023 - 2024" aria-label="Current Session"
                                                        name="session_name" required style="font-size:14px">
                                                </div>
                                                @canWrite
                                                <button class="btn btn-sm btn-outline-primary" type="submit" style='width:170px'> @lang('localizationkeys.CreateAcademicYear')</button>
                                                @endcanWrite
                                            </form>
                                        </div>
                                    </div>
                                    {{-- @endif --}}
                                    {{-- <div class="col-md-4 mb-4">
                                        <div class="p-3 border bg-light shadow-sm">
                                            <h6>@lang('localizationkeys.SetAcademicYear')</h6>
                                            <form action="{{ route('session.browse') }}" method="POST" id="setsessionForm">
                                                @csrf
                                                <div class="mb-3">
                                                    <select class="form-select form-select-sm" aria-label=".form-select-sm"
                                                        name="session_id" required>
                                                        @isset($school_sessions)
                                                            @foreach ($school_sessions as $school_session)
                                                                <option value="{{$school_session->id}}" {{ session('browse_session_id') == $school_session->id ? 'selected' : '' }}>
                                                                    {{$school_session->session_name}}
                                                                </option>
                                                            @endforeach
                                                        @endisset
                                                    </select>
                                                </div>
                                                @canWrite
                                                <button class="btn btn-sm btn-outline-primary " type="submit" style='width:170px'>@lang('localizationkeys.SetAcademicYear')</button>
                                                @endcanWrite
                                            </form>
                                        </div>
                                    </div> --}}
                                    {{-- @if ($latest_school_session_id == $current_school_session_id) --}}
                                    <div class="col-md-4 mb-4">
                                        <div class="p-3 border bg-light shadow-sm">
                                            <h6>@lang('localizationkeys.CreateSemester')</h6>
                                            <form action="{{ route('session.browse') }}" method="POST" id="setsessionForm">
                                                @csrf
                                                <div class="mb-3">
                                                    <select class="form-select form-select-sm" aria-label=".form-select-sm"
                                                        name="session_id" required onchange="this.form.submit()">
                                                        @isset($school_sessions)
                                                            @foreach ($school_sessions as $school_session)
                                                                <option value="{{$school_session->id}}" {{ session('browse_session_id') == $school_session->id ? 'selected' : '' }}>
                                                                    {{$school_session->session_name}}
                                                                </option>
                                                            @endforeach
                                                        @endisset
                                                    </select>
                                                </div>
                                                {{-- @canWrite
                                                <button class="btn btn-sm btn-outline-primary " type="submit" style='width:170px'>@lang('localizationkeys.SetAcademicYear')</button>
                                                @endcanWrite --}}
                                            </form>
                                            <form id='academicperiodcreate' action="{{ route('semester.store') }}" method="POST">
                                                @csrf
                                                <input type="hidden" name="session_id"
                                                    value="{{$current_school_session_id}}" class="my-form-control" style="font-size:14px">
                                                <div class="mt-2">
                                                    <p>@lang('localizationkeys.SemesterName')<sup><i
                                                                class="bi bi-asterisk text-danger"></i></sup>
                                                    </p>
                                                    <input type="text" class="my-form-control form-control-sm"
                                                        placeholder="Academic Semester Name" aria-label="Academic period name" value="{{ old('semester_name', $academicperiodname) }}"
                                                        name="semester_name" required style="font-size:14px">
                                                </div>
                                                <div class="mt-2">
                                                    <label for="inputStarts"
                                                        class="form-label">@lang('localizationkeys.StartDate')<sup><i
                                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                                    <input type="text"
                                                        id="start_date"
                                                        class="my-form-control form-control-sm"
                                                        name="start_date"
                                                        value="{{ old('start_date', isset($startDate) ? \Carbon\Carbon::parse($startDate)->format('d/m/Y') : '') }}"
                                                        placeholder="DD/MM/YYYY"
                                                        required style="font-size:14px">
                                                </div>
                                                <div class="mt-2">
                                                    <label for="inputEnds"
                                                        class="form-label">@lang('localizationkeys.EndDate')<sup><i
                                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                                    <input type="text"
                                                        id="end_date"
                                                        class="my-form-control form-control-sm"
                                                        name="end_date"
                                                        value="{{ old('end_date', isset($endDate) ? \Carbon\Carbon::parse($endDate)->format('d/m/Y') : '') }}"
                                                        placeholder="DD/MM/YYYY"
                                                        required style="font-size:14px">
                                                </div>
                                                @canWrite
                                                <button type="submit" class="mt-3 btn btn-sm btn-outline-primary " > @lang('localizationkeys.Create')</button>
                                                    @isset($academic_period)
                                                        <a href="{{ route('academic.edit', $academic_period->id) }}"  class="btn mt-3 btn-outline-primary btn-sm action-btn">
                                                            @lang('localizationkeys.Edit')
                                                        </a>
                                                    @endisset
                                                    @endcanWrite
                                            </form>
                                        </div>
                                    </div>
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