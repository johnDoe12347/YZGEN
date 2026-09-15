@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="container py-4">
                    <div class="d-flex justify-content-between align-items-center mb-2">
                        <p class="fw-bold " style="font-size: 20px"><i class="bi bi-calendar-plus"></i>
                            @lang('localizationkeys.NewClassTimetable')
                        </p>
                        <a href="{{ route('routine.list') }}" class="btn btn-outline-primary btn">
                            @lang('localizationkeys.ViewAll')
                        </a>
                    </div>
                    @include('session-messages')

                    <div class="card bg-white-10 shadow-sm">
                        <div class="card-body p-4">
                            <form action="{{ route('routine.store') }}" method="POST">
                                @csrf
                                <input type="hidden" name="session_id" value="{{ $current_school_session_id }}">
                                <input type="hidden" name="section_id" value=1>
                                <div class="row mb-3">
                                    <div class="col-md-6">
                                        <label class="form-label">@lang('localizationkeys.Class') <sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                        <select class="form-select" name="class_id" id="inputAssignToClass" required>
                                            @isset($classes)
                                                <option selected disabled>@lang('localizationkeys.SelectClass')</option>
                                                @foreach ($classes as $school_class)
                                                    <option value="{{ $school_class->id }}">{{ $school_class->class_name }}</option>
                                                @endforeach
                                            @endisset
                                        </select>
                                    </div>
                                    <div class="col-md-6 mb-0 mb-md-3 mt-2 mt-md-0">
                                        <label class="form-label">@lang('localizationkeys.SelectTeacher') <sup>
                                                <i class="bi bi-asterisk text-danger"></i>
                                            </sup></label>
                                        <select class="form-select text-black" name="teacher_id" id="teacher-select"
                                            required>
                                            <option value="">@lang('localizationkeys.ChooseTeacher')</option>
                                        </select>
                                    </div>
                                </div>
                                <div class="row mb-3">
                                    <div class="col-md-6 mb-3 mb-md-0">
                                        <label class="form-label">@lang('localizationkeys.SelectSubject')<sup><i
                                                    class="bi bi-asterisk text-danger"></i></sup></label>
                                        <select class="form-select" name="course_id" id="course-select" required></select>
                                    </div>
                                    <div class="col-md-6 mb-0 mb-md-3 mt-2 mt-md-0">
                                        <label class="form-label">@lang('localizationkeys.Weekday') <sup><i
                                                    class="bi bi-asterisk text-danger"></i></sup></label>
                                        <select class="form-select" name="weekday" required>
                                            <option value="1">@lang('localizationkeys.Monday')</option>
                                            <option value="2">@lang('localizationkeys.Tuesday')</option>
                                            <option value="3">@lang('localizationkeys.Wednesday')</option>
                                            <option value="4">@lang('localizationkeys.Thursday')</option>
                                            <option value="5">@lang('localizationkeys.Friday')</option>
                                            <option value="6">@lang('localizationkeys.Saturday')</option>
                                            <option value="7">@lang('localizationkeys.Sunday')</option>
                                        </select>
                                    </div>
                                    <div class="col-md-6 mb-0 mb-md-3 mt-2 mt-md-0">
                                        <label class="form-label">@lang('localizationkeys.StartDate') <sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                        <input type="time" class="form-control" name="start" placeholder="09:00 AM" required>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label">@lang('localizationkeys.EndDate') <sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                        <input type="time" class="form-control" name="end" placeholder="10:00 AM" required>
                                    </div>
                                </div>

                                <div class="text-end mt-4">
                                    <button type="submit" class="btn btn-outline-primary">
                                        @lang('localizationkeys.Save')
                                    </button>
                                    <a href="{{ route('routine.list') }}" class="btn btn-outline-danger">
                                        @lang('localizationkeys.Cancel')
                                    </a>
                                </div>
                            </form>
                        </div>
                    </div>

                    @include('layouts.footer')
                </div>
            </div>
        </div>
    </div>

    <script>
        $(document).ready(function () {
            $('#inputAssignToClass').change(function () {
                var classId = $(this).val();
                var url = '{{ route("get.sections.courses.teachers.by.classId") }}';
                $.ajax({
                    url: url,
                    type: 'GET',
                    data: { class_id: classId },
                    dataType: 'json',
                    success: function (response) {

                        // Courses
                        if (response.courses) {
                            var courseDropdown = $('#course-select');
                            courseDropdown.empty().append($('<option>').text('Choose subject/course').attr('value', ''));
                            response.courses.forEach(function (course) {
                                courseDropdown.append($('<option>').text(course.course_name).attr('value', course.id));
                            });
                        }

                        // Teachers
                        if (response.teachers) {
                            var teacherDropdown = $('#teacher-select');
                            teacherDropdown.empty().append($('<option>').text('Choose teacher').attr('value', ''));
                            response.teachers.forEach(function (teacher) {
                                teacherDropdown.append($('<option>').text(teacher.first_name).attr('value', teacher.id));
                            });
                        }

                    }
                });
            });
        });

    </script>
@endsection