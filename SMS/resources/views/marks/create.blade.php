@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ">
                        <p class="display-6 mb-2 fw-bold " style="font-size: 24px">
                            @lang('localizationkeys.GiveMarks')
                        </p>
                        @include('session-messages')
                        @if ($academic_setting['marks_submission_status'] == "on")
                            <p class="text-primary">
                                <i class="bi bi-exclamation-diamond-fill me-2"></i> @lang('localizationkeys.GiveMarkNote1')
                            </p>
                        @endif
                        <p class="text-primary">
                            <i class="bi bi-exclamation-diamond-fill me-2"></i> @lang('localizationkeys.GiveMarkNote2')
                        </p>
                        @if ($final_marks_submitted)
                            <p class="text-success">
                                <i class="bi bi-exclamation-diamond-fill me-2"></i> @lang('localizationkeys.MarksSubmitted')
                            </p>
                        @endif
                        <div class="mb-2 mt-2 bg-white-10 p-4" style="border-radius: 10px">
                            <form method="GET" action="{{ route('course.mark.create') }}" class="row mb-3 align-items-end">
                                <div class="col-md-3">
                                    <label for="class_id" class="form-label">@lang('localizationkeys.FilterByClass')</label>
                                    <select name="class_id" id="class_id" class="form-select" >
                                        <option value="">@lang('localizationkeys.SelectClass')</option>
                                        @foreach($school_classes as $class)
                                            <option value="{{ $class->id }}" {{ request('class_id') == $class->id ? 'selected' : '' }}>
                                                {{ $class->class_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                </div>
                                <div class="col-md-3">
                                    <label for="chapter_end_type_id"
                                        class="form-label">@lang('localizationkeys.SelectExam')</label>
                                    <select class="form-select" name="chapter_end_type_id" id="chapter_end_type_id"
                                        onchange="this.form.submit()" required>
                                        <option value="">@lang('localizationkeys.SelectExam')</option>
                                        @foreach ($chapter_end_name as $exam)
                                            <option value="{{ $exam->id }}" {{ request('chapter_end_type_id') == $exam->id ? 'selected' : '' }}>
                                                {{ $exam->chapter_end_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                </div>
                                <div class="col d-flex justify-content-end align-item-end mt-2 mt-md-0  mb-1">
                                    <a href="{{ route('marks.view') }}" class="btn btn-outline-primary btn"
                                        style="width: fit-content">
                                        @lang('localizationkeys.ViewMark')
                                    </a>
                                </div>
                            </form>
                            <form action="{{route('course.mark.store')}}" method="POST">
                                @csrf
                                <input type="hidden" name="session_id" value="{{$current_school_session_id}}">
                                <div class="row mt-3 bg-white-10" style="max-height: 500px;overflow-y:scroll">
                                    <div class="col">
                                        @if ($chapter_end_name && count($sectionStudents) > 0)
                                        <div class="table-responsive">
                                            <table class="table table-hover">
                                                <thead style="display: sticky;top:0px">
                                                    <tr>
                                                        <th>#</th>
                                                        <th scope="col">@lang('localizationkeys.StudentName')</th>
                                                        @isset($exams)
                                                            @foreach ($exams as $exam)
                                                                {{-- <th scope="col"><a href="#" data-bs-toggle="tooltip"
                                                                        data-bs-placement="top"
                                                                        title="View {{$exam->exam_name}} exam rules">{{$exam->exam_name}}</a>
                                                                </th> --}}
                                                                <th scope="col"><a href="#" data-bs-toggle="tooltip"
                                                                        data-bs-placement="top"
                                                                        title="View {{$exam->exam_name}} exam rules">{{$exam->course->course_name ?? "N/A"}}</a>
                                                                </th>
                                                            @endforeach
                                                        @endisset
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                        @foreach ($sectionStudents as $index => $sectionStudent)
                                                            @php
                                                                $studentId = $sectionStudent->student->id;
                                                                $studentMarks = $students_with_marks[$studentId] ?? collect();
                                                            @endphp

                                                            <tr>
                                                                <td>{{ $index + 1 }}</td>
                                                                <td>{{ $sectionStudent->student->first_name }}</td>

                                                                @isset($exams)
                                                                    @foreach ($exams as $exam)
                                                                        @php
                                                                            $existingMark = $studentMarks->firstWhere('exam_id', $exam->id);
                                                                        @endphp

                                                                        <td>
                                                                            <input type="number"
                                                                                class="form-control"
                                                                                name="student_mark[{{ $studentId }}][{{ $exam->id }}]"
                                                                                min="0"
                                                                                max="100"
                                                                                value="{{ old(
                                                                                    'student_mark.' . $studentId . '.' . $exam->id,
                                                                                    $existingMark->marks ?? ''
                                                                                ) }}">
                                                                        </td>
                                                                    @endforeach
                                                                @endisset
                                                            </tr>
                                                        @endforeach
                                                    <input type="hidden" name="studentCount"
                                                        value="{{count($sectionStudents)}}">
                                                    <input type="hidden" name="chapter_end_type_id" id="chapter_end_type_id"
                                                        value="{{ request('chapter_end_type_id') }}">
                                                    <input type="hidden" name="class_id" value="{{$class_id}}">
                                                    <input type="hidden" name="section_id" value="1">
                                                </tbody>
                                            </table>
                                        </div>
                                        @else
                                            <p class="text-danger">
                                                <i class="bi bi-exclamation-diamond-fill me-2"></i> @lang('localizationkeys.NoStudentsInThisClassExam')
                                            </p>
                                        @endif
                                    </div>

                                </div>
                                {{-- <div class="row justify-content-between mb-3"> --}}
                                    @if(!$final_marks_submitted && count($exams) > 0 && count($sectionStudents) > 0)
                                        <div class="col-3">
                                            <button type="submit" class="btn btn-outline-primary">
                                                @lang('localizationkeys.Save')</button>
                                        </div>
                                    @else
                                        @if($final_marks_submitted)
                                            <div class="col-5">
                                                <p class="text-success">
                                                    <i class="bi bi-exclamation-diamond-fill me-2"></i> You have submitted Final
                                                    Marks
                                                    <i class="bi bi-stars"></i>.
                                                </p>
                                            </div>
                                        @else
                                            <div class="col-5">
                                                <p class="text-primary">
                                                    <i class="bi bi-exclamation-diamond-fill me-2"></i> Create Exam to give marks.
                                                </p>
                                            </div>
                                        @endif
                                    @endif
                                    {{-- <div class="col-3">
                                        <button type="button" class="btn btn-outline-primary"><i class="bi bi-check2"></i>
                                            Submit Marks</button>
                                    </div> --}}
                                    {{--
                                </div> --}}
                            </form>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
    <script>
        var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'))
        var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
            return new bootstrap.Tooltip(tooltipTriggerEl)
        })
    </script>
@endsection