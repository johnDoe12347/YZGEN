@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row">
        {{-- Left menu --}}
        @include('layouts.left-menu')

        {{-- Main content --}}
        <div class="col mt-3">
            <div class="d-flex justify-content-between align-items-center mb-3">
                <h2>@lang('localizationkeys.PaymentDetails')</h2>
                <a href="{{ route('teacherfeespayment.print', ['id' => $payment->id]) }}" 
                   class="btn btn-outline-dark" target="_blank">
                    @lang('localizationkeys.Print')
                </a>
            </div>

            {{-- Payment details card --}}
            <div class="card">
                <div class="card-body">
                    <table class="table table-borderless text-start mb-0">
                        <tbody>
                            @if(isset($payment->teacher))
                            <tr>
                                <th style="width: 35%;">@lang('localizationkeys.Name')</th>
                                <td>= {{ $payment->teacher->first_name ?? 'N/A' }}</td>
                            </tr>
                            @endif
                            <tr>
                                <th style="width: 35%;">@lang('localizationkeys.Position')</th>
                                <td>= {{ $payment->teacher->teacher_level ?? 'N/A' }}</td>
                            </tr>
                            @if(isset($payment->payment_for))
                            <tr>
                                <th>@lang('localizationkeys.PaymentFor')</th>
                                <td>= {{ \Carbon\Carbon::parse($payment->payment_for)->format('F Y') }}</td>
                            </tr>
                            @endif
                            @if(isset($payment->payment_date))
                            <tr>
                                <th>@lang('localizationkeys.PaymentDate')</th>
                                <td>= {{ \Carbon\Carbon::parse($payment->payment_date)->format('Y-m-d') }}</td>
                            </tr>
                            @endif
                            
                            @if(isset($payment->amount))
                            <tr>
                                <th>@lang('localizationkeys.Amount')</th>
                                <td>= {{ number_format($payment->amount) }}</td>
                            </tr>
                            @endif
                            @if(isset($payment->fees_status))
                            <tr>
                                <th>@lang('localizationkeys.PaymentStatus')</th>
                                <td>= {{ $payment->fees_status }}</td>
                            </tr>
                            @endif
                            @if(isset($payment->payment_method))
                            <tr>
                                <th>@lang('localizationkeys.Method')</th>
                                <td>= {{ $payment->payment_method }}</td>
                            </tr>
                            @endif
                            @if(isset($payment->remarks))
                            <tr>
                                <th>@lang('localizationkeys.Remarks')</th>
                                <td>= {{ $payment->remarks }}</td>
                            </tr>
                            @endif
                            <tr>
                                <th>@lang('localizationkeys.CreateAt')</th>
                                <td>= {{ \Carbon\Carbon::parse($payment->created_at)->format('Y-m-d H:i:s') }}</td>
                            </tr>
                            @if($payment->received_img_url)
                            <tr>
                                <th>@lang('localizationkeys.ReceivedImg')</th>
                                <td>= <a href="{{ $payment->received_img_url }}" target="_blank">@lang('localizationkeys.View')</a></td>
                            </tr>
                            @endif
                        </tbody>
                    </table>
                </div>
            </div>

            {{-- Back button --}}
            <a href="{{ url()->previous() }}" class="btn btn-outline-primary mt-3">
                @lang('localizationkeys.BackToList')
            </a>
        </div>
    </div>
</div>
@endsection
