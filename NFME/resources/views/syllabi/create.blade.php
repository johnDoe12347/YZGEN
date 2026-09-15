@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <p class=" my-3 fw-bold" style="font-size: 26px"><i class="bi bi-journal-text"></i>
                        @lang('localizationkeys.CreateSyllabus')</p>
                    <div class="col-md-5 ps-4">
                        @include('session-messages')
                        <div class="p-3 border bg-light shadow-sm">
                            <form action="{{route('syllabus.store')}}" method="POST" enctype="multipart/form-data">
                                @csrf
                                <input type="hidden" name="session_id" value="{{$current_school_session_id}}">
                                <div class="mb-3">
                                    <p>@lang('localizationkeys.SyllabusHeader')</p>
                                    <select class="form-select" name="class_id" required id="inputAssignToClass">
                                        @isset($school_classes)
                                            <option selected disabled>@lang('localizationkeys.SelectClass')</option>
                                            @foreach ($school_classes as $school_class)
                                                <option value="{{$school_class->id}}">{{$school_class->class_name}}</option>
                                            @endforeach
                                        @endisset
                                    </select>
                                </div>
                                <div class="mb-3">
                                    <p class="mb-2">@lang('localizationkeys.SelectSubject'):<sup><i
                                                class="bi bi-asterisk text-primary"></i></sup></p>
                                    <select class="form-select" id="course-select" name="course_id">
                                    </select>
                                </div>
                                <div class="mb-3">
                                    <label for="syllabus-name"
                                        class="form-label">@lang('localizationkeys.SyllabusName')</label>
                                    <input type="text" class="form-control" id="syllabus-name" name="syllabus_name"
                                        placeholder="သင်ရိုးညွန်း Name" required>
                                </div>
                                <div class="form-group mb-3">
                                    <label for="syllabus-file"
                                        class="form-label">@lang('localizationkeys.SyllabusFile')</label>
                                    <input type="file" name="file" class="form-control" id="syllabus-file"
                                        accept=".jpg,.jpeg,.bmp,.png,.gif,.doc,.docx,.csv,.rtf,.xlsx,.xls,.txt,.pdf,.zip"
                                        required>
                                </div>
                                <div class="mb-4">
                                    <button type="submit" class="btn btn-outline-primary"><i class="bi bi-check2"></i>
                                        @lang('localizationkeys.Create')</button>
                                </div>
                            </form>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
    <script>
        $(document).ready(function () {
            $('#inputAssignToClass').change(function () {
                var classId = $(this).val();
                var url = '{{ route("get.sections.courses.by.classId") }}';
                url = url.replace('classId', classId);
                $.ajax({
                    url: url,
                    type: 'GET',
                    data: { class_id: classId },
                    dataType: 'json',
                    success: function (response) {
                        if (response.courses) {
                            var sectionsDropdown = $('#course-select');
                            sectionsDropdown.empty();
                            sectionsDropdown.append($('<option>').text('select course').attr('value', 0))
                            response.courses.forEach(function (section) {
                                sectionsDropdown.append($('<option>').text(section.course_name).attr('value', section.id));
                            });
                        }
                    }
                })
            })
        });
    </script>
@endsection