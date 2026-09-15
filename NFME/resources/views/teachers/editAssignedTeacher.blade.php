@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')
        <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
            <h3 class="my-4">Edit Assigned Teacher</h3>
            <form method="POST" action="{{ route('assigned-teacher.update', $assignment->id) }}" class="col-md-6 bg-white-10 p-2">
                @csrf
                @method('PUT')
                <input type="hidden" name="teacher_id" value="{{ $assignment->teacher_id }}">

                <div class="mb-3">
                    <label for="teacher_id" class="form-label">Teacher</label>
                    <select class="form-select" disabled>
                        @foreach($teachers as $teacher)
                            <option value="{{ $teacher->id }}" {{ $assignment->teacher_id == $teacher->id ? 'selected' : '' }}>
                                {{ $teacher->first_name }}
                            </option>
                        @endforeach
                    </select>
                </div>

                <div class="mb-3">
                    <label for="class_id" class="form-label">Class</label>
                    <select name="class_id" id="getcoursebyclass" class="form-select" required>
                        <option selected disabled>Please select a class</option>
                        @foreach($classes as $class)
                            <option value="{{ $class->id }}" {{ $assignment->class_id == $class->id ? 'selected' : '' }}>
                                {{ $class->class_name }}
                            </option>
                        @endforeach
                    </select>
                </div>

                <div class="mb-3">
                    <label for="course_id" class="form-label">Course</label>
                    <select name="course_id" id="course-select" class="form-select" required>
                        <option value="">Please select a course</option>
                        @foreach($courses as $course)
                            @if($course->class_id == $assignment->class_id)
                                <option value="{{ $course->id }}" {{ $assignment->course_id == $course->id ? 'selected' : '' }}>
                                    {{ $course->course_name }}
                                </option>
                            @endif
                        @endforeach
                    </select>
                </div>

                {{-- Use hidden input to always send 0 if unchecked --}}
                <input type="hidden" name="is_main_on_class_subject" value="0">
                <div class="form-check mb-3">
                    <input type="checkbox" class="form-check-input" id="is_main_on_class_subject" name="is_main_on_class_subject" value="1"
                        {{ $assignment->is_main_on_class_subject ? 'checked' : '' }}>
                    <label class="form-check-label" for="is_main_on_class_subject">Main Subject</label>
                </div>

                <button type="submit" class="btn btn-success">Update</button>
                <a href="{{ route('assigned.teachers.index') }}" class="btn btn-secondary">Cancel</a>
            </form>
        </div>
    </div>
</div>

<script>
    $(document).ready(function(){
        const selectedCourseId = "{{ $assignment->course_id }}";

        $('#getcoursebyclass').on('change', function(){
            const classId = $(this).val();
            const url = '{{ route("get.sections.courses.by.classId", ":id") }}'.replace(':id', classId);

            $.ajax({
                url: url,
                type: 'GET',
                dataType: 'json',
                success: function(response) {
                    const courseDropdown = $('#course-select');
                    courseDropdown.empty();
                    courseDropdown.append('<option value="">Please select a course</option>');

                    response.courses.forEach(function(course) {
                        const isSelected = course.id == selectedCourseId ? 'selected' : '';
                        courseDropdown.append(`<option value="${course.id}" ${isSelected}>${course.course_name}</option>`);
                    });
                },
                error: function() {
                    alert('Failed to load courses.');
                }
            });
        });
    });
</script>
@endsection
