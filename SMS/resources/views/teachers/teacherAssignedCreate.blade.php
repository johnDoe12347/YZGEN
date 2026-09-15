@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')
        
        <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
            <h3 class="my-4">@lang('localizationkeys.AssignTeacher')</h3>
            @include('session-messages')
            <form method="POST" action="{{ route('teacher.assign') }}" class="col-md-6 bg-white-10 p-2">
                @csrf
                <input type="hidden" name="session_id" value="{{$current_school_session_id}}">

                <div class="mb-3">
                    <p class="mt-2">@lang('localizationkeys.SelectTeacher'):<sup><i class="bi bi-asterisk text-danger"></i></sup></p>
                        <select class="form-select form-select-sm" aria-label=".form-select-sm" name="teacher_id" required>
                            @isset($teachers)
                             <option selected disabled>@lang('localizationkeys.SelectTeacher')</option>
                                @foreach ($teachers as $teacher)
                                    <option value="{{$teacher->id}}">{{$teacher->first_name}}</option>
                                @endforeach
                            @endisset
                         </select>
                </div>
                <div class="mb-3">
                    <p>@lang('localizationkeys.AssignToSemester')<sup><i class="bi bi-asterisk text-danger"></i></sup></p>
                        <select class="form-select form-select-sm" aria-label=".form-select-sm" name="semester_id" required>
                            @isset($semesters)
                                @foreach($semesters as $semester)
                                <option value="{{$semester->id}}">{{$semester->semester_name}}</option>
                                @endforeach
                            @endisset
                        </select>
                </div>
                <div>
                    <p>@lang('localizationkeys.AssignToClass')<sup><i class="bi bi-asterisk text-danger"></i></sup></p>
                        <select id="inputAssignToClass" class="form-select form-select-sm" aria-label=".form-select-sm" name="class_id" required>
                            @isset($school_classes)
                                <option selected disabled>@lang('localizationkeys.SelectClass')</option>
                                    @foreach ($school_classes as $school_class)
                                        <option value="{{$school_class->id}}">{{$school_class->class_name}}</option>
                                    @endforeach
                           @endisset
                        </select>
                 </div>
                <input type="hidden" name="section_id" value="1">
                <div>
                    <p class="mt-2">@lang('localizationkeys.AssignToSubject')<sup><i class="bi bi-asterisk text-danger"></i></sup></p>
                        <select class="form-select form-select-sm" id="course-select" name="course_id" required>
                            <option selected disabled>@lang('localizationkeys.ChooseSubject')/option>
                        </select>
                </div>

                <div class="form-check mt-3">
                    <input type="hidden" name="is_main_on_class_subject" value="0">

                    <input class="form-check-input" type="checkbox" name="is_main_on_class_subject" id="is_main_on_class_subject" value="1">

                        <label class="form-check-label" for="is_main_on_class_subject">@lang('localizationkeys.MianOnClass')</label>
                </div>
                
                <button type="submit" class="mt-3 btn btn-sm btn-outline-primary">@lang('localizationkeys.Assign')</button>
                <a href="{{ route('assigned.teachers.index') }}">
                    <button type="button" class="mt-3 btn btn-sm btn-outline-danger">
                         @lang('localizationkeys.Cancel')
                    </button>
                 </a>
            </form>
        </div>
    </div>
</div>
<script>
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
@endsection
