@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4">
                        <h1 class="display-6 my-3 fw-bold" style="font-size: 20px;"><i class="bi bi-file-plus"></i>
                            @lang('localizationkeys.CreateExam')</h1>
                        @include('session-messages')
                        <div class="row">
                            <div class="col-md-5 mb-4">
                                <div class="p-3 border bg-light shadow-sm">
                                    <form action="{{route('exam.store')}}" method="POST">
                                        @csrf
                                        <input type="hidden" name="session_id" value="{{$current_school_session_id}}">
                                        <div>
                                            <p>@lang('localizationkeys.SelectSemester'):<sup><i
                                                        class="bi bi-asterisk text-primary"></i></sup></p>
                                            <select class="form-select" name="semester_id">
                                                @isset($semesters)
                                                    <option selected disabled>@lang('localizationkeys.SemesterPlaceholder')
                                                    </option>
                                                    @foreach ($semesters as $semester)
                                                        <option value="{{$semester->id}}">{{$semester->semester_name}}</option>
                                                    @endforeach
                                                @endisset
                                            </select>
                                        </div>
                                        <div>
                                            <p class="mt-2">@lang('localizationkeys.SelectClass'):<sup><i
                                                        class="bi bi-asterisk text-primary"></i></sup></p>
                                            <select class="form-select" name="class_id" id="getcoursebyclass">
                                                @isset($classes)
                                                    <option selected disabled>@lang('localizationkeys.ClassPlaceholder')
                                                    </option>
                                                    @foreach ($classes as $school_class)
                                                        <option value="{{$school_class->id}}">{{$school_class->class_name}}</option>
                                                    @endforeach
                                                @endisset
                                            </select>
                                        </div>
                                        <div>
                                            <p class="mt-2">@lang('localizationkeys.SubjectPlaceholder'):<sup><i
                                                        class="bi bi-asterisk text-primary"></i></sup></p>
                                            <select class="form-select" id="course-select" name="course_id">
                                            </select>
                                        </div>
                                        <div class="mt-2">
                                            <p>@lang('localizationkeys.ExamName')<sup><i
                                                        class="bi bi-asterisk text-primary"></i></sup></p>
                                            <select class="form-select" name="exam_name" id="exam-name-select">
                                                <option selected disabled>@lang('localizationkeys.ExamPlaceholder')</option>
                                                @foreach ($exam_name as $exam)
                                                    <option value="{{$exam->chapter_end_name}}" data-id="{{$exam->id}}">
                                                        {{$exam->chapter_end_name}}
                                                    </option>
                                                @endforeach
                                            </select>

                                            <input type="hidden" name="chapter_end_type_id" id="chapter-end-type-id">

                                        </div>
                                        <div class="mt-2">
                                            <label for="inputStarts"
                                                class="form-label">@lang('localizationkeys.StartDate')<sup><i
                                                        class="bi bi-asterisk text-primary"></i></sup></label>
                                            <input type="datetime-local" class="form-control" id="inputStarts"
                                                name="start_date" placeholder="Starts">
                                        </div>
                                        <div class="mt-2">
                                            <label for="inputEnds"
                                                class="form-label">@lang('localizationkeys.EndDate')<sup><i
                                                        class="bi bi-asterisk text-primary"></i></sup></label>
                                            <input type="datetime-local" class="form-control" id="inputEnds" name="end_date"
                                                placeholder="Ends">
                                        </div>
                                        <button type="submit" class="mt-3 btn btn-sm btn-outline-primary"><i
                                                class="bi bi-check2"></i> @lang('localizationkeys.Create')</button>
                                    </form>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
    <script>
        $(document).ready(function () {
            $('#getcoursebyclass').change(function () {
                var classId = $(this).val();
                var url = '{{ route("get.sections.courses.by.classId") }}';
                $.ajax({
                    url: url,
                    type: 'GET',
                    data: { class_id: classId },
                    dataType: 'json',
                    success: function (response) {
                        if (response.courses) {
                            var courseDropdown = $('#course-select');
                            courseDropdown.empty();
                            courseDropdown.append($('<option>').text('Please select a course').attr('value', 0));
                            response.courses.forEach(function (course) {
                                courseDropdown.append($('<option>').text(course.course_name).attr('value', course.id));
                            });
                        }
                    }
                });
            });
        });
        $('#exam-name-select').change(function () {
            var selectedId = $(this).find(':selected').data('id');
            $('#chapter-end-type-id').val(selectedId);
        });

    </script>
@endsection