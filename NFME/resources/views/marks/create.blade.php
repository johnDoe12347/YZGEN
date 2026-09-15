@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4">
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
                        <form method="GET" action="{{ route('course.mark.create') }}" class="row mb-3 align-items-end">
                            <div class="col-md-3">
                                <label for="class_id" class="form-label">@lang('localizationkeys.FilterByClass')</label>
                                <select name="class_id" id="class_id" class="form-select" onchange="this.form.submit()">
                                    <option value="">@lang('localizationkeys.SelectClass')</option>
                                    @foreach($school_classes as $class)
                                        <option value="{{ $class->id }}" {{ request('class_id') == $class->id ? 'selected' : '' }}>
                                            {{ $class->class_name }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>

                            <div class="col-md-3">
                                <label for="chapter_end_type_id" class="form-label">@lang('localizationkeys.SelectExam')</label>
                                <select class="form-select" name="chapter_end_type_id" id="chapter_end_type_id" onchange="this.form.submit()">
                                        <option value="">@lang('localizationkeys.SelectExam')</option>
                                        @foreach ($chapter_end_name as $exam)
                                            <option value="{{ $exam->id }}" {{ request('chapter_end_type_id') == $exam->id ? 'selected' : '' }}>
                                                {{ $exam->chapter_end_name }}
                                            </option>
                                        @endforeach
                                </select>
                            </div>

                            <div class="col-md-3 mt-2 mt-md-0  mb-1">
                                <a href="{{ route('marks.view') }}" class="btn btn-outline-primary btn"
                                    style="width: fit-content">
                                    <i class="bi bi-list-ul"></i> @lang('localizationkeys.ViewMark')
                                </a>
                            </div>
                        </form>
                        <form action="{{route('course.mark.store')}}" method="POST">
                            @csrf
                            <input type="hidden" name="session_id" value="{{$current_school_session_id}}">
                            <div class="row mt-3 bg-white-10" style="max-height: 500px;overflow-y:scroll">
                                <div class="col">
                                    <div class="table-responsive">
                                        <table class="table table-hover">
                                            <thead style="display: sticky;top:0px">
                                                <tr>
                                                    <th scope="col">@lang('localizationkeys.StudentName')</th>
                                                    @isset($exams)
                                                    {{-- @php
                                                    dd($exams)
                                                    @endphp --}}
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
                                                @isset($exams)
                                                    @isset($students_with_marks)
                                                        @foreach ($students_with_marks as $id => $students_with_mark)
                                                            @php
                                                                $markedExamCount = 0;
                                                            @endphp
                                                            <tr>
                                                                <td>{{$students_with_mark[0]->student->first_name}}
                                                                    {{$students_with_mark[0]->student->last_name}}</td>
                                                                @foreach ($students_with_mark as $st)
                                                                    <td>
                                                                        <input type="number" step="0.01" class="form-control"
                                                                            name="student_mark[{{$students_with_mark[0]->student->id}}][{{$exams[$markedExamCount]->id}}]"
                                                                            value={{$st->marks}} min="0" max="100">
                                                                    </td>
                                                                    @php
                                                                        $markedExamCount++;
                                                                    @endphp
                                                                @endforeach
                                                                @php
                                                                    $students_with_markCount = count($students_with_mark);
                                                                    $examCount = count($exams);
                                                                    $gt = 0;
                                                                    if ($students_with_markCount < $examCount) {
                                                                        $gt = $examCount - $students_with_markCount;
                                                                    }
                                                                @endphp
                                                                @for ($i = 0; $i < $gt; $i++)
                                                                                    <td>
                                                                                        <input type="number" step="0.01" class="form-control"
                                                                                            name="student_mark[{{$students_with_mark[0]->student->id}}][{{$exams[$markedExamCount]->id}}]"
                                                                                            min="0" max="100">
                                                                                    </td>
                                                                    @php
                                                                        $markedExamCount++;
                                                                    @endphp
                                                                @endfor
                                                            </tr>
                                                        @endforeach
                                                    @endisset
                                                @endisset
                                                @if(count($students_with_marks) < 1)
                                                    @foreach ($sectionStudents as $sectionStudent)
                                                        <tr>
                                                            <td>{{$sectionStudent->student->first_name}}</td>
                                                            @isset($exams)
                                                                @foreach ($exams as $exam)
                                                                    <td>
                                                                        <input type="number" class="form-control"
                                                                            name="student_mark[{{$sectionStudent->student->id}}][{{$exam->id}}]"
                                                                            min="0" max="100">
                                                                    </td>
                                                                @endforeach
                                                            @endisset
                                                        </tr>
                                                    @endforeach
                                                @endif
                                                <input type="hidden" name="studentCount"
                                                    value="{{count($sectionStudents)}}">
                                                <input type="hidden" name="semester_id" value="{{$semester_id}}">
                                                <input type="hidden" name="class_id" value="{{$class_id}}">
                                                <input type="hidden" name="section_id" value="1">
                                            </tbody>
                                        </table>
                                    </div>
                                </div>

                            </div>
                            {{-- <div class="row justify-content-between mb-3"> --}}
                                @if(!$final_marks_submitted && count($exams) > 0)
                                    <div class="col-3">
                                        <button type="submit" class="btn btn-outline-primary"><i class="bi bi-check2"></i>
                                            @lang('localizationkeys.Save')</button>
                                    </div>
                                @else
                                    @if($final_marks_submitted)
                                        <div class="col-5">
                                            <p class="text-success">
                                                <i class="bi bi-exclamation-diamond-fill me-2"></i> You have submitted Final Marks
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