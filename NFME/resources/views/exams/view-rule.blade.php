@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4">
                        <h1 class="display-6 my-3 fw-bold" style="font-size: 20px;">
                            <i class="bi bi-file-text"></i>@lang('localizationkeys.ExamRules')
                        </h1>
                        <div class="mb-4 bg-white border shadow-sm p-3">
                            <table class="table table-responsive">
                                <thead>
                                    <tr>
                                        <th scope="col">@lang('localizationkeys.TotalMark')</th>
                                        <th scope="col">@lang('localizationkeys.PassMark')</th>
                                        <th scope="col">@lang('localizationkeys.MarkNote')</th>
                                        <th scope="col">@lang('localizationkeys.Actions')</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    @foreach ($exam_rules as $exam_rule)
                                                                    <tr>
                                                                        <td>{{$exam_rule->total_marks}}</td>
                                                                        <td>{{$exam_rule->pass_marks}}</td>
                                                                        <td>{{$exam_rule->marks_distribution_note}}</td>
                                                                        <td>
                                                                            <div class="btn-group" role="group">
                                                                                <a type="button" href="{{route('exam.rule.edit', [
                                            'exam_rule_id' => $exam_rule->id
                                        ])}}" class="btn btn-sm btn-outline-primary"><i class="bi bi-pen"></i>
                                                                                    @lang('localizationkeys.Edit')</a>
                                                                                <form action="{{ route('exam.rule.delete', $exam_rule->id) }}" method="#"
                                                                                    style="display:inline;" hidden>
                                                                                    @csrf
                                                                                    @method('DELETE')
                                                                                    <button type="submit" class="btn btn-sm btn-outline-danger"
                                                                                        onclick="return confirm('Are you sure you want to delete this record?');">
                                                                                        <i class="bi bi-trash"></i> @lang('localizationkeys.Delete')
                                                                                    </button>
                                                                                </form>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                    @endforeach
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
@endsection